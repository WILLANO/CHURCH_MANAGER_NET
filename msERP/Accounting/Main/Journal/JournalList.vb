Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports System.Data
Imports System.Data.OleDb
Imports System.Configuration
Imports System.Net
Imports System.Text
Imports System.IO

Public Class JournalList

    'Copy times 
    Dim nCopy As Integer = 1
    'number of Start Page 
    Dim sPage As Integer = 1
    'number of End Page 
    Dim ePage As Integer = 3
    'printer name 
    Dim PrinterName As String = ""
    Dim newFile As String = ""

    Dim PrintSet As Boolean = False
    Dim SaveSet As Boolean = False
    Dim destinationPath As String = Environment.SpecialFolder.Desktop
    Dim FrmShown As Boolean = False
    Dim dJID As Integer
    Dim dActID As Integer
    Dim dClassID As Integer
    Dim dSuppilerID As Integer
    Dim dCustomerID As Integer
    Dim dDepositToID As Integer
    Dim dPymtMtdID As Integer
    Dim dPostedID As Integer
    Dim dNameID As Integer
    Dim Payeecount As Integer
    Dim dTransTypeID As Integer
    Dim isApproved As Boolean = False
    Dim dApproved As Integer = 0

    Dim ClientID As Integer

#Region "Journal"

    'Journal
    Dim jisNew As Boolean = True
    Dim jmyJID As Integer
    Dim jdtd As Date = Date.Now()
    Dim jjNo As String = "Pymt/ "
    Dim jPONo As String = ""
    Dim jchqNo As String = ""
    Dim jttpID As Integer = 5 'Payment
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
    Dim jtblID As Integer = 1
    Dim jtblName As String = "Customers"
    Dim jclsID As Integer = 2
    Dim jpymthID As Integer = 2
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
    Dim jBankExRate As Double = 1.0
    Dim jlinkedto As Integer = 0
    Dim jCurr As Integer = CoHomeCurrID
    Dim jCurrBank As Integer = CoHomeCurrID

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

    Dim TryPath As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

    Private _TransTypeID As Integer
    Private _currencyID As Integer
    Private _UsersID As Integer
    Private _CustomerID As Integer
    Private _SupplierID As Integer
    Private _SearchJournalID As Integer

    Dim CurrencyCount As Integer = 0
    Dim Titlecount As Integer = 0
    Dim UserCount As Integer = 0
    Dim ChildIDs As Boolean = False

    Public Property _isChild() As Boolean
        Get
            Return ChildIDs
        End Get
        Set(ByVal value As Boolean)
            ChildIDs = value
        End Set
    End Property


    Public Property TransTypeID() As Integer
        Get
            Return _TransTypeID
        End Get
        Set(ByVal value As Integer)
            _TransTypeID = value
        End Set
    End Property

    Public Property SearchJournalID() As Integer
        Get
            Return _SearchJournalID
        End Get
        Set(ByVal value As Integer)
            _SearchJournalID = value
        End Set
    End Property

    Public Property UsersID() As Integer
        Get
            Return _UsersID
        End Get
        Set(ByVal value As Integer)
            _UsersID = value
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

#Region "Properties"

    Dim _ClntIDj As Integer
    Public Property _jClntID() As Integer
        Get
            Return _ClntIDj
        End Get
        Set(ByVal value As Integer)
            _ClntIDj = value
        End Set
    End Property

    Dim _ActIDj As Integer
    Public Property _jActID() As Integer
        Get
            Return _ActIDj
        End Get
        Set(ByVal value As Integer)
            _ActIDj = value
        End Set
    End Property

    Dim _OperationIDj As Integer
    Public Property _jOperationID() As Integer
        Get
            Return _OperationIDj
        End Get
        Set(ByVal value As Integer)
            _OperationIDj = value
        End Set
    End Property

    Dim _TableIDj As Integer
    Public Property _jTableID() As Integer
        Get
            Return _TableIDj
        End Get
        Set(ByVal value As Integer)
            _TableIDj = value
        End Set
    End Property

    Dim _TransTypej As Integer = 0
    Public Property _jTransType() As Integer
        Get
            Return _TransTypej
        End Get
        Set(ByVal value As Integer)
            _TransTypej = value
        End Set
    End Property

    Dim _JCrDrIDj As Integer
    Public Property _jJCrDrID() As Integer
        Get
            Return _JCrDrIDj
        End Get
        Set(ByVal value As Integer)
            _JCrDrIDj = value
        End Set
    End Property

    Dim _JDCrDrIDj As Integer
    Public Property _jJDCrDrID() As Integer
        Get
            Return _JDCrDrIDj
        End Get
        Set(ByVal value As Integer)
            _JDCrDrIDj = value
        End Set
    End Property

    Dim _Postingj As Boolean
    Public Property _jPosting() As Boolean
        Get
            Return _Postingj
        End Get
        Set(ByVal value As Boolean)
            _Postingj = value
        End Set
    End Property

    Dim _ClosedFYj As Boolean
    Public Property _jClosedFY() As Boolean
        Get
            Return _ClosedFYj
        End Get
        Set(ByVal value As Boolean)
            _ClosedFYj = value
        End Set
    End Property

    Dim Journj As String
    Public Property jJourn() As String
        Get
            Return Journj
        End Get
        Set(ByVal value As String)
            Journj = value
        End Set
    End Property

    Dim JournNoGenj As String
    Public Property jJournNoGen() As String
        Get
            Return JournNoGenj
        End Get
        Set(ByVal value As String)
            JournNoGenj = value
        End Set
    End Property

#End Region


    Public Sub Naming()

        'Dim i As Integer = 0
        'Dim Rws As Integer = Me.JournalDataGridView.RowCount

        'If con.State = ConnectionState.Closed Then con.Open() 'Open connection

        'Do While i < Rws

        '    Dim myID As Integer = Me.JournalDataGridView(Me.dgridNameID.DisplayIndex, i).Value
        '    Dim TableID As Integer = Me.JournalDataGridView(Me.JournalDataGridTableID.DisplayIndex, i).Value
        '    ' Dim useID As Integer = Me.JournalDataGridView(Me.dgvStaffID.DisplayIndex, i).Value


        '    Dim dr As OleDbDataReader
        '    Dim rows As New OleDbCommand
        '    Dim Str As String = ""

        '    Dim thisUser As String = ""
        '    Dim sNam As String = ""
        '    Dim fNam As String = ""
        '    Dim mNam As String = ""
        '    Dim Nam As String = ""
        '    Dim isEmp As Boolean = False
        '    Dim isSup As Boolean = False
        '    Dim isPayee As Boolean = False
        '    Dim DonorName As String = ""
        '    Dim CoName As String = ""

        '    Select Case TableID

        '        Case 1, 4 'Customer

        '            Str = "SELECT * FROM Customer WHERE CustomerID = " & myID
        '            rows.CommandText = Str
        '            rows.Connection = con
        '            dr = rows.ExecuteReader
        '            Do While dr.Read()
        '                If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
        '                If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
        '                If Not dr("MiddleName") Is DBNull.Value Then mNam = dr("MiddleName")
        '                If Not dr("Donor") Is DBNull.Value Then DonorName = dr("Donor")
        '                Exit Do
        '            Loop
        '            If TableID = 1 Then Nam = fNam & " " & mNam & " " & sNam Else Nam = DonorName

        '            '   If TableID = 1 Then Me.JournalDataGridView.Else(Nam = DonorName)

        '        Case 2 'Supplier

        '            Str = "SELECT * FROM Employee WHERE EmployeeID = " & myID
        '            rows.CommandText = Str
        '            rows.Connection = con
        '            dr = rows.ExecuteReader
        '            Do While dr.Read()
        '                If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
        '                If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
        '                If Not dr("MiddleName") Is DBNull.Value Then mNam = dr("MiddleName")
        '                If Not dr("CompanyName") Is DBNull.Value Then CoName = dr("CompanyName")

        '                If Not dr("isEmployee") Is DBNull.Value Then isEmp = dr("isEmployee")
        '                If Not dr("isSupplier") Is DBNull.Value Then isSup = dr("isSupplier")
        '                If Not dr("isPayee") Is DBNull.Value Then isPayee = dr("isPayee")
        '                Exit Do
        '            Loop

        '            If isEmp Then
        '                Nam = fNam & " " & mNam & " " & sNam & " (Employee)"
        '            ElseIf isSup Then
        '                If CoName.Length > 1 Then Nam = CoName & " (Supplier)" Else Nam = fNam & " " & mNam & " " & sNam & " (Supplier)"
        '            ElseIf isPayee Then
        '                Nam = sNam & " (Payee)"
        '            End If

        '        Case 3 'Tenant

        '        Case 5 'LandLord
        '            Nam = "Accounts"
        '        Case 6 'Users
        '            Nam = "Items"
        '        Case 8
        '            Nam = "Staff/Employees"
        '        Case 9
        '            Nam = "Others"
        '        Case 0
        '            Nam = "Organization"
        '    End Select

        '    Me.JournalDataGridView(Me.dgridName.DisplayIndex, i).Value = Nam
        '    i += 1
        'Loop

        'If con.State = ConnectionState.Open Then con.Close() 'Close connection

    End Sub

    'Private Sub FillUsers()

    '    Dim i As Integer = 0
    '    Dim Rws As Integer = Me.JournalDataGridView.RowCount

    '    If con.State = ConnectionState.Closed Then con.Open() 'Open connection

    '    Do While i < Rws

    '        Dim myID As Integer = Me.JournalDataGridView(Me.dgvStaffID.DisplayIndex, i).Value

    '        Dim dr As OleDbDataReader
    '        Dim rows As New OleDbCommand
    '        Dim Str As String = ""
    '        Str = "SELECT * FROM Users WHERE UsersID = " & myID
    '        rows.CommandText = Str
    '        rows.Connection = con
    '        dr = rows.ExecuteReader

    '        Dim thisUser As String = ""
    '        Dim sNam As String = ""
    '        Dim fNam As String = ""
    '        Dim mNam As String = ""
    '        Dim Nam As String = ""

    '        Do While dr.Read()
    '            If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
    '            If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
    '            If Not dr("UserName") Is DBNull.Value Then mNam = dr("UserName")
    '            Exit Do
    '        Loop
    '        Nam = fNam & " " & sNam & " (UserName = ) " & mNam

    '        Me.JournalDataGridView(Me.dgvUsers.DisplayIndex, i).Value = Nam
    '        i += 1
    '    Loop

    '    If con.State = ConnectionState.Open Then con.Close() 'Close connection

    'End Sub

    Private Sub FillTransactionName()

        'Dim i As Integer = 0
        'Dim Rws As Integer = Me.JournalDataGridView.RowCount

        'If con.State = ConnectionState.Closed Then con.Open() 'Open connection

        'Do While i < Rws

        '    Dim myID As Integer = Me.JournalDataGridView(Me.dgvTransTypeID.DisplayIndex, i).Value

        '    Dim dr As OleDbDataReader
        '    Dim rows As New OleDbCommand
        '    Dim Str As String = ""
        '    Str = "SELECT TransType FROM TransType WHERE TransTypeID = " & myID
        '    rows.CommandText = Str
        '    rows.Connection = con
        '    dr = rows.ExecuteReader

        '    Dim thisUser As String = ""
        '    Dim sNam As String = ""
        '    Dim fNam As String = ""
        '    Dim mNam As String = ""
        '    Dim Nam As String = ""

        '    Do While dr.Read()
        '        If Not dr("TransType") Is DBNull.Value Then sNam = dr("TransType")
        '        ' If Not dr("TransTypeID") Is DBNull.Value Then fNam = dr("TransTypeID")
        '        Exit Do
        '    Loop
        '    Nam = sNam

        '    '  If fNam = 16 Or fNam = 17 Then


        '    ' End If
        '    Me.JournalDataGridView(Me.dgvTransType.DisplayIndex, i).Value = Nam
        '    i += 1

        'Loop

        '   If con.State = ConnectionState.Open Then con.Close() 'Close connection

    End Sub


    Private Sub LoadPayeeList(ByVal TransTypeID As Integer)

        Dim item As ListItem 'this is a class file
        Payeecount = 0
        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

            Dim selIndex As Integer = 0
            Select Case TransTypeID

                Case 2, 3, 4, 12, 23, 6, 14, 29

                    Me.PayeeIDComboBox.Enabled = True
                    Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
                    Dim myRow As MainDataSet.EmployeeRow

                    Me.PayeeIDComboBox.Items.Clear()
                    Me.PayeeIDComboBox.BeginUpdate()
                    Me.PayeeIDComboBox.Items.Add("All Clients")

                    For Each myRow In Me.MyDataSet.Employee.Select("isSupplier = True")


                        Dim coNam As String = ""
                        Dim FNam As String = ""
                        Dim SNam As String = ""
                        Dim MNam As String = ""
                        Dim EmpNo As String = ""
                        If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                        If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                        If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                        If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                        If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                        Dim myName As String = SNam & " " & FNam & " " & MNam

                        If myRow.isEmployee Then myName = myName & " - " & EmpNo & " (Employee)"
                        If myRow.isPayee Then myName = SNam & " (Payee)"
                        If myRow.isSupplier Then
                            If coNam <> "" Then
                                myName = coNam & " (Supplier)"
                            Else
                                myName = myName & " (Supplier)"
                            End If
                        End If

                        ' Add item to combobox
                        item = New ListItem(myName, myRow.EmployeeID)

                        Payeecount += 1
                        If myRow.EmployeeID = _PayeeID Then
                            selIndex = Payeecount
                        End If
                        Me.PayeeIDComboBox.Items.Add(item)

                    Next

                    Me.PayeeIDComboBox.EndUpdate()

                    If _PayeeID > 0 Then
                        Me.PayeeIDComboBox.SelectedIndex = selIndex - 1
                    Else
                        Me.PayeeIDComboBox.SelectedIndex = -1
                        Me.PayeeIDComboBox.Text = "All Clients"

                    End If

                    MainMDI.StatusLabel.Text = "Ready..."

                Case 1, 5, 8, 11, 22, 20

                    Me.PayeeIDComboBox.Enabled = True

                    Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
                    Dim myRow As MainDataSet.CustomerRow

                    Me.PayeeIDComboBox.Items.Clear()
                    Me.PayeeIDComboBox.BeginUpdate()

                    Me.PayeeIDComboBox.Items.Add("All Members")

                    For Each myRow In Me.MyDataSet.Customer.Select("CustomerID > 0", "CustomerDetails ASC")

                        Dim coNam As String = ""
                        Dim FNam As String = ""
                        Dim SNam As String = ""
                        Dim MNam As String = ""
                        Dim MemNo As String = ""
                        Dim myName As String = ""
                        Dim DonorName As String = ""
                        Dim isDonor As Boolean = False

                        If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                        If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                        If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                        If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                        If myRow.CustomerID = 1 Then
                            myName = FNam
                        Else
                            If isDonor Then
                                myName = DonorName
                            Else
                                myName = myRow.CustomerDetails
                            End If
                        End If

                        ' Add item to combobox
                        item = New ListItem(myName, myRow.CustomerID)
                        Payeecount += 1
                        If myRow.CustomerID = _PayeeID And chPayeeTyp = 1 Then
                            selIndex = Payeecount
                        End If
                        Me.PayeeIDComboBox.Items.Add(item)

                    Next

                    Me.PayeeIDComboBox.EndUpdate()

                    If _PayeeID > 0 Then
                        Me.PayeeIDComboBox.SelectedIndex = selIndex - 1
                    Else
                        Me.PayeeIDComboBox.SelectedIndex = -1
                        Me.PayeeIDComboBox.Text = "All Clients"

                    End If
                    MainMDI.StatusLabel.Text = "Ready..."

                Case Else

                    Me.PayeeIDComboBox.Text = "No Client"
                    Me.PayeeIDComboBox.Enabled = False
                    MainMDI.StatusLabel.Text = "No Client involved"
            End Select


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Client", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentPayeeID() As Integer
        If Me.PayeeIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.PayeeIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If
    End Function

    Private Sub JournalList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub LoadJournalsList()
        Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)

        Me.ConvertButton.Visible = False

        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)

        Me.SearchCriteriaComboBox.Text = "-Search-"

        Me.JournalBindingSource.Sort = "Dated DESC"
        JournalBindingSource.Filter = "Active = 0 And TransTypeID = 0 And TableID = 0 And CompanyID =" & 0


        dJID = Me.dgridJournalID.DisplayIndex
        dActID = Me.dgridAccountID.DisplayIndex
        dClassID = Me.JournalDataGridClassID.DisplayIndex
        dSuppilerID = Me.dgvsProviderID.DisplayIndex
        dCustomerID = Me.JournalDataGridCustomerID.DisplayIndex
        dDepositToID = Me.dgridActDepositedTo.DisplayIndex
        dPymtMtdID = Me.JournalDataGridPymtMethodID.DisplayIndex
        dPostedID = Me.JournalDataGridPosted.DisplayIndex
        dNameID = Me.dgridNameID.DisplayIndex

        'Added
        dApproved = Me.dgvApproved.DisplayIndex


        dTransTypeID = Me.dgvTransTypeID.DisplayIndex

        ClientID = Me.JournalDataGridTableID.DisplayIndex

        Me.ClientCategoryTableAdapter.Fill(Me.MyDataSet.ClientCategory)
        Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
        Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.PaymentDetailsTableAdapter.Fill(Me.MyDataSet.PaymentDetails)
        Me.OperationTableAdapter.Fill(Me.MyDataSet.Operation)
        Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)
        Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.AuditTrailTableAdapter.Fill(Me.MyDataSet.AuditTrail)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.AcHeadingTableAdapter.Fill(Me.MyDataSet.AcHeading)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.AcBSTypeTableAdapter.Fill(Me.MyDataSet.AcBSType)

        Select Case _jTransType
            Case 4, 9, 10, 14, 16, 17, 21
                Me.ViewButton.Visible = False
                Me.PrintButton.Visible = False
                Me.ExportButton.Visible = False
            Case Else
                Me.ViewButton.Visible = True
                Me.PrintButton.Visible = True
                Me.ExportButton.Visible = True
        End Select

        If _jTransType = 1 Then Me.EditButton.Visible = False Else Me.EditButton.Visible = True

        Me.SearchDateTimePicker.Visible = False
        Me.NameTextBox.Visible = True

        Call LoadTransactionList()
        Call LoadUsers()
        Call LoadPayMethod()

        Call LoadCurrency()
        Me.TransTypeBindingSource.Sort = "TransType ASC"

        Me.PayeeIDComboBox.SelectedIndex = -1
        Me.PayeeIDComboBox.Text = "All Clients"
        FormatMe(Me.TotalAmountTextBox)

        Me.FromDateTimePicker.Value = DateAdd(DateInterval.Month, -1, Date.Now())
        Me.MyTotalTextBox.Text = 0.0
    End Sub




    Private Sub GridStyles()

        JournalDataGridView.EnableHeadersVisualStyles = False
        JournalDataGridView.ColumnHeadersHeight = 30
        ' Set the header height

        ' Customize the header style
        With JournalDataGridView.ColumnHeadersDefaultCellStyle
            .BackColor = Color.MediumSeaGreen
            .ForeColor = Color.White  ' Optional: To ensure text is readable
            .Font = New Font("Segoe UI", 10, FontStyle.Bold) ' Optional: Adjust font style
            .Alignment = DataGridViewContentAlignment.MiddleLeft ' Center-align header text
        End With
        ' Set the style for the grid contents
        With JournalDataGridView.DefaultCellStyle
            .Font = New Font("Segoe UI", 9, FontStyle.Regular) ' Font size and style
            .ForeColor = Color.Black   ' Cell text color
            .BackColor = Color.White       ' Optional: Ensure background color is set if needed
        End With

        JournalDataGridView.RowTemplate.Height = 25

    End Sub

    Private Sub JournalList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)

        Me.SearchDateTimePicker.Visible = False
        Me.NameTextBox.Visible = True

        If _SearchJournalID > 0 Then
            JournalBindingSource.Filter = "JournalID = " & _SearchJournalID

        Else
            JournalBindingSource.Filter = "JournalID = 0"

        End If

        Call LoadTransactionList()
        Call LoadUsers()
        Call LoadCurrency()
        Call LoadPayMethod()
        Me.TransTypeBindingSource.Sort = "TransTypeID ASC"

        Me.PayeeIDComboBox.SelectedIndex = -1
        Me.PayeeIDComboBox.Text = "All Clients"
        FormatMe(Me.TotalAmountTextBox)

        Me.FromDateTimePicker.Value = DateAdd(DateInterval.Month, 0, Date.Now())
        Me.MyTotalTextBox.Text = 0.0

        Call GridStyles()

        If Not LoginGroupID = 99 Then
            Me.DeleteButton.Enabled = False
            MainMDI.StatusLabel.Text = "Contact System Admin to make any changes...."
        End If

    End Sub

    Private Sub CheckControls(ByVal _JTransType As Integer)
        Select Case _JTransType
            Case 4, 9, 10, 16, 17, 21
                Me.ViewButton.Visible = False
                Me.PrintButton.Visible = False
                Me.ExportButton.Visible = False
            Case Else
                Me.ViewButton.Visible = True
                Me.PrintButton.Visible = True
                Me.ExportButton.Visible = True
        End Select
    End Sub

    Private Sub GetSerialNo()

        Dim i As Integer = 0
        Dim count As Integer = 0
        Dim Amt As Double = 0

        Dim rws As Integer = Me.JournalDataGridView.RowCount
        Do While i < rws
            count += 1
            Me.JournalDataGridView(Me.dgvSerial.DisplayIndex, i).Value = count
            Me.JournalDataGridView(Me.dgvSerial.DisplayIndex, i).Value = count

            If Me.JournalDataGridView(Me.dgvApproved.DisplayIndex, i).Value = True Then
                Me.JournalDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.Cyan
            Else
                Me.JournalDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.WhiteSmoke

            End If
            Amt += Me.JournalDataGridView(Me.dgvTotalAmt.DisplayIndex, i).Value

            i += 1
        Loop

        Me.MyTotalTextBox.Text = count
        Me.TotalAmountTextBox.Text = Amt
        Call FormatMe(Me.TotalAmountTextBox)

    End Sub

    Private Sub LoadCustomersList()

        Dim item As ListItem 'this is a class file
        Titlecount = 0

        Dim TransTypeID As Integer = Me.GetCurrentTransactionTypeID

        Select Case TransTypeID

            Case 1

            Case 2

            Case 3


        End Select


        Dim myRow As MainDataSet.TransTypeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)

            Me.PayeeIDComboBox.Items.Clear()
            Me.PayeeIDComboBox.BeginUpdate()

            Me.PayeeIDComboBox.Items.Add("All Transactions")

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.TransType.Select("TransTypeID <> 25 And TransTypeID <> 16 And TransTypeID <> 17 And TransTypeID <> 30")

                item = New ListItem(myRow.TransType.Trim, myRow.TransTypeID)

                Titlecount += 1

                If myRow.TransTypeID = _TransTypeID Then
                    selIndex = Titlecount
                End If

                Me.PayeeIDComboBox.Items.Add(item)

            Next

            Me.PayeeIDComboBox.EndUpdate()

            If _TransTypeID > 0 Then
                Me.PayeeIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.PayeeIDComboBox.SelectedIndex = -1
                Me.PayeeIDComboBox.Text = "-Select CLient-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load CLients", MessageBoxButtons.OK, MessageBoxIcon.Stop)

        End Try

    End Sub

    Private Function GetCurrentCustomerID() As Integer
        If Me.TransactionTypeComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.TransactionTypeComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadTransactionList()

        Dim item As ListItem 'this is a class file
        Titlecount = 0

        Dim myRow As MainDataSet.TransTypeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)

            Me.TransactionTypeComboBox.Items.Clear()
            Me.TransactionTypeComboBox.BeginUpdate()

            If _SearchJournalID = 0 Then Me.TransactionTypeComboBox.Items.Add("All Transactions")
            Dim selIndex As Integer = 0
            Dim SrchStr As String = ""

            If _SearchJournalID > 0 Then
                SrchStr = "TransTypeID = 8"
                _TransTypeID = 8
            Else
                SrchStr = "TransTypeID = 16 Or TranstypeID = 1 Or TranstypeID = 8 Or TranstypeID = 20 Or TranstypeID = 29 Or TranstypeID = 5 Or TranstypeID = 11 Or TranstypeID = 14 Or TranstypeID = 22 Or TranstypeID = 3 Or TranstypeID = 4 Or TranstypeID = 6 Or TranstypeID = 2 Or TranstypeID = 22 Or TranstypeID = 30 Or TranstypeID = 28 Or TranstypeID = 27 Or TranstypeID = 29"

            End If

            For Each myRow In Me.MyDataSet.TransType.Select(SrchStr, "TransType ASC")
                '.Select("TransTypeID <> 25 And TransTypeID <> 16 And TransTypeID <> 17 And TransTypeID <> 30")
                item = New ListItem(myRow.TransType.Trim, myRow.TransTypeID)

                Titlecount += 1

                If myRow.TransTypeID = _TransTypeID Then
                    selIndex = Titlecount
                End If


                Me.TransactionTypeComboBox.Items.Add(item)

            Next
            Me.TransactionTypeComboBox.Sorted = True

            Me.TransactionTypeComboBox.EndUpdate()

            If _SearchJournalID > 0 Then

            Else

            End If
            If _TransTypeID > 0 Then
                Me.TransactionTypeComboBox.SelectedIndex = selIndex - 1

            Else
                Me.TransactionTypeComboBox.SelectedIndex = -1
                Me.TransactionTypeComboBox.Text = "-Select Transaction-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Transation", MessageBoxButtons.OK, MessageBoxIcon.Stop)

        End Try

    End Sub

    Private Function GetCurrentTransactionTypeID() As Integer
        If Me.TransactionTypeComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.TransactionTypeComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadCurrency()

        Dim item As ListItem 'this is a class file
        CurrencyCount = 0

        Dim myRow As MainDataSet.CurrencyRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
            Me.CurrencyIDComboBox.Items.Clear()
            Me.CurrencyIDComboBox.BeginUpdate()

            Me.CurrencyIDComboBox.Items.Add("All Currencies")

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Currency

                item = New ListItem(myRow.Currency.Trim, myRow.CurrencyID)

                CurrencyCount += 1

                If myRow.CurrencyID = _currencyID Then
                    selIndex = CurrencyCount
                End If

                Me.CurrencyIDComboBox.Items.Add(item)

            Next

            Me.CurrencyIDComboBox.EndUpdate()

            If _currencyID > 0 Then
                Me.CurrencyIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.CurrencyIDComboBox.SelectedIndex = -1
                Me.CurrencyIDComboBox.Text = "-Filter Currency-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Currency", MessageBoxButtons.OK, MessageBoxIcon.Stop)

        End Try

    End Sub

    Private Function GetCurrentCurrencyID() As Integer
        If Me.CurrencyIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.CurrencyIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadUsers()
        Dim item As ListItem 'this is a class file
        UserCount = 0

        Dim myRow As MainDataSet.UsersRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)

            Me.UsersComboBox.Items.Clear()
            Me.UsersComboBox.BeginUpdate()


            Dim selIndex As Integer = 0

            Me.UsersComboBox.Items.Add("All Users")

            For Each myRow In Me.MyDataSet.Users

                item = New ListItem(myRow.Username.Trim, myRow.UsersID)

                UserCount += 1

                If myRow.UsersID = _UsersID Then
                    selIndex = UserCount
                End If

                Me.UsersComboBox.Items.Add(item)

            Next

            Me.UsersComboBox.EndUpdate()

            If _UsersID > 0 Then
                Me.UsersComboBox.SelectedIndex = selIndex - 1

            Else
                Me.UsersComboBox.SelectedIndex = -1
                Me.UsersComboBox.Text = "-Select User-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load User", MessageBoxButtons.OK, MessageBoxIcon.Stop)

        End Try

    End Sub

    Private Function GetCurrentUserID() As Integer
        If Me.UsersComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.UsersComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadPayMethod()
        Dim item As ListItem 'this is a class file
        UserCount = 0

        Dim myRow As MainDataSet.PymtMethodRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)

            Me.PayMethodIDComboBox.Items.Clear()
            Me.PayMethodIDComboBox.BeginUpdate()


            Dim selIndex As Integer = 0

            Me.PayMethodIDComboBox.Items.Add("All Payments")

            For Each myRow In Me.MyDataSet.PymtMethod

                item = New ListItem(myRow.PymtMethod.Trim, myRow.PymtMethodID)

                UserCount += 1

                If myRow.PymtMethodID = _UsersID Then
                    selIndex = UserCount
                End If

                Me.PayMethodIDComboBox.Items.Add(item)

            Next

            Me.PayMethodIDComboBox.EndUpdate()

            'If _UsersID > 0 Then
            '    Me.PayMethodIDComboBox.SelectedIndex = selIndex - 1

            'Else
            Me.PayMethodIDComboBox.SelectedIndex = 0
            ' Me.PayMethodIDComboBox.Text = "-Select User-"

            ' End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Payments", MessageBoxButtons.OK, MessageBoxIcon.Stop)

        End Try

    End Sub

    Private Function GetCurrentPayMethod() As Integer
        If Me.PayMethodIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.PayMethodIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadTransActions()

        Me.NotesReportsButton.Visible = False

        If Not FrmShown Then Exit Sub

        If Me.TransactionTypeComboBox.SelectedIndex > -1 And Me.TransactionTypeComboBox.SelectedIndex <= Titlecount Then

            Dim myUserID As Integer = 0
            Dim myTransType As String = ""
            Dim TransTypeID As Integer = 0

            Me.SearchCriteriaComboBox.Enabled = True
            Me.NameTextBox.Enabled = True
            Me.SearchGroupBox.Enabled = True

            If Me.UsersComboBox.SelectedIndex = -1 Then
                myUserID = 0
            ElseIf Me.UsersComboBox.SelectedIndex > 0 Then
                myUserID = Me.GetCurrentUserID()

            ElseIf Me.UsersComboBox.SelectedIndex = 0 Then
                myUserID = 0
            End If

            If Me.TransactionTypeComboBox.SelectedIndex = 0 Then
                TransTypeID = 0
            Else
                TransTypeID = Me.GetCurrentTransactionTypeID
            End If

            If _SearchJournalID > 0 Then TransTypeID = 8

            Me.ConvertButton.Visible = False

            dJID = Me.dgridJournalID.DisplayIndex
            dActID = Me.dgridAccountID.DisplayIndex
            dClassID = Me.JournalDataGridClassID.DisplayIndex
            dSuppilerID = Me.dgvsProviderID.DisplayIndex
            dCustomerID = Me.JournalDataGridCustomerID.DisplayIndex
            dDepositToID = Me.dgridActDepositedTo.DisplayIndex
            dPymtMtdID = Me.JournalDataGridPymtMethodID.DisplayIndex
            dPostedID = Me.JournalDataGridPosted.DisplayIndex
            dNameID = Me.dgridNameID.DisplayIndex

            'Added
            dApproved = Me.dgvApproved.DisplayIndex


            dTransTypeID = Me.dgvTransTypeID.DisplayIndex

            ClientID = Me.JournalDataGridTableID.DisplayIndex

            'Reset the Search
            Me.SearchCriteriaComboBox.SelectedIndex = -1
            Me.NameTextBox.Text = ""
            Me.SearchCriteriaComboBox.Text = "-Search-"
            Me.SearchDateTimePicker.Visible = False
            Me.NameTextBox.Visible = True
            Me.JournalBindingSource.Sort = "Dated DESC, JournalID DESC"
            Me.dgvBillNo.Visible = False
            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

            Me.JournalDataGridCustomerID.Visible = False

            Me.dgvsProviderID.Visible = False
            Me.dgvisSent.Visible = False

            If TransTypeID > 0 Then

                Select Case TransTypeID

                    Case 0 'AllTransactions

                    Case 1 'Invoice

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "   Delivery Note"
                        Dim CurTitleNam As String = ""
                        If CoProductID = 2 Then
                            MainMDI.StatusLabel.Text = "Donor Obligations ... "
                            CurTitleNam = " Donor Obligations"
                            _TableID = 4 'Customer
                            Journ = "Donor Obligations"
                            JournNoGen = "Obl"
                            Me.dgridTotalAmt.HeaderText = "Amount Obligated"


                        Else
                            MainMDI.StatusLabel.Text = "Member Pledges... "
                            CurTitleNam = " Member Pledges"
                            _TableID = 1 'Customer
                            Journ = "Member Pledges"
                            JournNoGen = "Inv"
                            Me.dgridTotalAmt.HeaderText = "Amount Pledged"


                        End If
                        'Assign Values
                        _TransType = 1 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.JournalDataGridTableID.Visible = False


                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = True

                        Me.PrintButton.Visible = True

                        Me.CloneButton.Visible = False
                        Me.EditButton.Visible = False

                        Call Filter()

                        Me.JournalBindingSource.Filter = mySrchStr & " And " & "Active = 1 And TableID IN(1, 4) And CompanyID = " & MyCompanyID

                        If CoProductID = 2 Then
                            Me.Text = " Donor Obligations"
                            Me.dgridJournalNo.HeaderText = "Obligations No"
                        Else
                            Me.Text = " Member Pledges"
                            Me.dgridJournalNo.HeaderText = "Pledge No"

                        End If

                        Call Naming()
                        'Call FillUsers()

                        Call CalculateTotals()
                        '  Call LoadPayeeList(TransTypeID)

                        Me.SplitContainer1.Panel2Collapsed = False

                        Me.JournalDataGridCustomerID.Visible = True


                    Case 13

                        Me.NotesReportsButton.Visible = False
                        Me.NotesReportsButton.Text = "   Delivery Note"
                        Dim CurTitleNam As String = ""

                        MainMDI.StatusLabel.Text = "Employee Items Issuances... "
                        CurTitleNam = "  Employee Items Issuances... "
                        _TableID = 8 'Customer
                        Journ = "Employee Items Issuances... "
                        JournNoGen = "SII"
                        Me.dgridTotalAmt.HeaderText = "Amount Value"


                        'Assign Values
                        _TransType = 13 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.JournalDataGridTableID.Visible = False


                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False

                        Me.PrintButton.Visible = True

                        Me.CloneButton.Visible = False
                        Me.EditButton.Visible = False
                        Call Filter()

                        Me.JournalBindingSource.Filter = mySrchStr & " And " & "Active = 1 And TableID =  8"
                        Me.Text = " Employee Item Issuances"
                        Me.dgridJournalNo.HeaderText = "Issuance No"


                        Call Naming()

                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.EditButton.Visible = True
                    Case 2 'Purchase Order

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "Goods Received Note"

                        MainMDI.StatusLabel.Text = "Purchase Orders ... "

                        Dim CurTitleNam As String = " Purchase Orders"
                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 2 'PO
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Purchase Order"
                        JournNoGen = "PO "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.NotesReportsButton.Visible = True
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        Me.Text = " Purchase Orders"
                        Me.dgridJournalNo.HeaderText = "PO No"




                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Call Naming()
                        'Call FillUsers()
                        Call CalculateTotals()
                        ' 'Call FillTransactionName()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.JournalDataGridCustomerID.Visible = False


                    Case 3 'Pay Bill

                        MainMDI.StatusLabel.Text = "Payments made ... "

                        Dim CurTitleNam As String = " Payments made"

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 3 'Pay Bill
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Pay Bill "
                        JournNoGen = "PB "


                        Select Case CoProductID

                            Case 1
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                            Case 2
                                If LoginGroupID = 5 Then Me.ReverseButton.Visible = True
                            Case 3
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                        End Select

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 3 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 3 And TableID = 2 And CompanyID = " & MyCompanyID
                        'End If

                        Me.SplitContainer1.Panel2Collapsed = False

                        Me.EditButton.Visible = False
                        Me.CloneButton.Visible = False
                        Me.Text = " Payments made"
                        Me.dgridJournalNo.HeaderText = "Ref. No"

                        Me.dgridTotalAmt.HeaderText = "Amount Received"
                        Me.JournalDataGridTableID.Visible = False

                        Me.dgridisReversed.Visible = False
                        '.dgridisReverse.Visible = True



                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.JournalDataGridCustomerID.Visible = False

                        Me.dgvsProviderID.Visible = True
                        Me.JournalDataGridPymtMethodID.Visible = True

                    Case 4 'Bill

                        MainMDI.StatusLabel.Text = "Bills ... "

                        Dim CurTitleNam As String = " Bills"
                        Me.SplitContainer1.Panel2Collapsed = False

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 4 'Bill
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Bill "
                        JournNoGen = "Bill "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then

                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 4 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 4 And TableID = 2 And CompanyID = " & MyCompanyID

                        '  End If
                        Me.Text = " Bills"
                        Me.dgridJournalNo.HeaderText = "Bill No"
                        Me.EditButton.Text = "Details"
                        Me.CloneButton.Visible = False



                        Me.ExportButton.Visible = False
                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 5 'Receive Payment

                        MainMDI.StatusLabel.Text = "Payments Received ... "

                        Dim CurTitleNam As String = " Payments Received"

                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 5 'Receive Payment
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Receive Payment"
                        JournNoGen = "RP "

                        ' If RoleID = 1 Then Me.ReverseButton.Visible = True
                        Select Case CoProductID
                            Case 1
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                            Case 2
                                If LoginGroupID = 5 Then Me.ReverseButton.Visible = True Else Me.ReverseButton.Visible = False
                            Case 3
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                        End Select


                        If CoProductID = 2 Then Me._jTableID = 4 Else Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        'Test Code

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 5 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 5 And TableID = 1 And CompanyID = " & MyCompanyID
                        'End If


                        Me.EditButton.Visible = False
                        Me.CloneButton.Visible = False

                        Me.Text = " Payments Received"
                        Me.dgridJournalNo.HeaderText = "Ref. No"
                        Me.dgridCredits.Visible = True
                        Me.dgridCreditsBF.Visible = True

                        Me.dgridTotalAmt.HeaderText = "Amount Received"
                        Me.JournalDataGridTableID.Visible = False

                        Me.dgridisReversed.Visible = True
                        '.dgridisReverse.Visible = True


                        '  
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        JournalDataGridPymtMethodID.Visible = True
                    Case 6 'Item Receiptcount

                        MainMDI.StatusLabel.Text = "Item Receipts ... "

                        Dim CurTitleNam As String = " Item Receipts"

                        'Assign Values
                        _TableID = 2
                        _TransType = 6 'Item Receipt
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Item Receipt "
                        JournNoGen = "Rcp "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen


                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 6 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 6 And TableID = 2 And CompanyID = " & MyCompanyID

                        '  End If
                        Me.Text = " Item Receipts"
                        Me.dgridJournalNo.HeaderText = "Receipt No"
                        Me.ViewButton.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 7 'SalesOrder


                        Me.ConvertButton.Visible = True

                        MainMDI.StatusLabel.Text = "Recieved Orders ... "

                        Dim CurTitleNam As String = " Credit Memos Issued"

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

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False




                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 7 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 7 And TableID = 1 And CompanyID = " & MyCompanyID

                        ' End If
                        Me.Text = " Recieved Orders"
                        Me.dgridJournalNo.HeaderText = "Order No"
                        Me.NotesReportsButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False


                    Case 8 'CashSales

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "   Delivery    Note"
                        Me.dgvBillNo.Visible = False
                        MainMDI.StatusLabel.Text = "Tithes and Offerings ... "
                        Me.dgvisSent.Visible = True

                        Dim CurTitleNam As String = " Tithes && Offerings"
                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 8 'Cash Sales
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Tithes && Offerings"
                        JournNoGen = "CS "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.ReverseButton.Visible = False
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = True
                        Me.PrintButton.Visible = True
                        Me.dgvisSent.Visible = True

                        Call Filter()


                        If _SearchJournalID > 0 Then

                            Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID & " And JournalID = " & _SearchJournalID

                        Else
                            Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        End If

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 8 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 8 And TableID = 1 And CompanyID = " & MyCompanyID

                        ' End If

                        Me.Text = " Tithes && Offerings"
                        Me.dgridJournalNo.HeaderText = "Receipt No"
                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.JournalDataGridCustomerID.Visible = True

                        JournalDataGridPymtMethodID.Visible = True
                    Case 9 'Bank Deposit

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 9 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 9 And CompanyID = " & MyCompanyID
                        'End If
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 10 'Bank Transfer

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 10 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 10 And CompanyID = " & MyCompanyID
                        'End If
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID


                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 11 'Credit Memo

                        MainMDI.StatusLabel.Text = "Credit Memos ... "

                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 11 'Credit Memo
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Credit Memo"
                        JournNoGen = "CrM "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID
                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 11 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 11 And TableID = 1 And CompanyID = " & MyCompanyID

                        'End If
                        Me.Text = " Credit Memos Issued"
                        Me.dgridJournalNo.HeaderText = "Ref. No"


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                    Case 33
                        MainMDI.StatusLabel.Text = "Employee Items Returns..."

                        'Assign Values
                        _TableID = 8 'Customer
                        _TransType = 33 'Credit Memo
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Employee Items Returns"
                        JournNoGen = "EIR "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 8 And CompanyID = " & MyCompanyID
                        Me.Text = " Employee Items Returns"
                        Me.dgridJournalNo.HeaderText = "Return No"


                        Call Naming()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                    Case 12 'DebitMemo TableID2

                        MainMDI.StatusLabel.Text = "Debit Memo ... "

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 12 'Debit Memo
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Debit Memo"
                        JournNoGen = "DrM "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 12 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 12 And TableID = 2 And CompanyID = " & MyCompanyID
                        'End If

                        Me.Text = " Debit Memos Issued"
                        Me.dgridJournalNo.HeaderText = "Ref. No"



                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True

                        Call Naming()

                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()

                        Me.SplitContainer1.Panel2Collapsed = False



                    Case 14 'CashPurchases

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "Goods Received Note"

                        MainMDI.StatusLabel.Text = "Direct Expenses ... "

                        Dim CurTitleNam As String = " Direct Expenses"

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 14 'Cash Purchase
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Direct Expenses "
                        JournNoGen = "CP "


                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 14 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 14 And TableID = 2 And CompanyID = " & MyCompanyID

                        '  End If
                        Me.Text = " Direct Expenses"
                        Me.dgridJournalNo.HeaderText = "Ref. No"



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = True
                        Me.PrintButton.Visible = True

                        Me.dgvsProviderID.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 15 'Direct Debit

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 15 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 15 And CompanyID =" & MyCompanyID

                        'End If
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 16 'Capitalisation
                        _TableID = 0 'Supplier

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()

                    Case 17 'Amortisation

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        ' Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 17 And CompanyID = " & MyCompanyID
                        Call CalculateTotals()
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.PrintButton.Visible = False

                    Case 18 'Bank Charges

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 18 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 18 And CompanyID = " & MyCompanyID

                        ' End If
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 19 'Bank Interest

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 19 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 19 And CompanyID = " & MyCompanyID

                        ' End If
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 20 'Estimate

                        Me.ConvertButton.Visible = True

                        Dim CurTitleNam As String = " Quotations"

                        MainMDI.StatusLabel.Text = "Quotations ... "

                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 20 'Estimate
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Quotation"
                        JournNoGen = "Est "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen


                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True
                        Me.CloneButton.Enabled = False
                        'TODO: Filter the Records based on the user Privilege

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 20 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 20 And TableID = 1 And CompanyID = " & MyCompanyID

                        'End If
                        Me.Text = " Quotations"
                        Me.dgridJournalNo.HeaderText = "Ref. No"


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 21 'Write Cheque

                        MainMDI.StatusLabel.Text = "Cheques... "

                        Me.Text = "Cheques"

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 21 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 21 And CompanyID = " & MyCompanyID

                        'End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 22 'Make Refund

                        MainMDI.StatusLabel.Text = "Refunds ... "

                        Me.Text = "Make Refunds..."
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 22 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 22 And CompanyID = " & MyCompanyID

                        '   End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 23 'Receive Refund

                        MainMDI.StatusLabel.Text = "Recieve Refund..."
                        Me.Text = "Recieve Refunds"

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 23 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 23 And CompanyID =" & MyCompanyID

                        'End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 24 'Bank Interest Earned

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 24 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 24 And CompanyID = " & MyCompanyID
                        '   End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 25 'None Posting

                        Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 25 And CompanyID =" & MyCompanyID
                        Call CalculateTotals()
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False


                    Case 26 'Capital Reverse

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 26 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 26 And CompanyID = " & MyCompanyID
                        'End If
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 27 'ContraEntries

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID


                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 27 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 27 And CompanyID = " & MyCompanyID
                        'End If


                        'Assign Values
                        _TableID = 0 'Customer
                        _TransType = 27 'Contra
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Contra-Entry"
                        JournNoGen = "CEntry"

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 28 'BankingUndepositedFunds

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID


                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransType = 28 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 28 And CompanyID = " & MyCompanyID
                        ' End If
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                    Case 29 'Purchase Inquiry


                        Select Case CoProductID
                            Case 1
                                If RoleID = 1 Then Me.ConvertButton.Visible = True
                            Case 2
                                If LoginGroupID = 7 Then Me.ConvertButton.Visible = True 'Procure
                            Case 3
                                If RoleID = 1 Then Me.ConvertButton.Visible = True
                        End Select


                        MainMDI.StatusLabel.Text = "Purchase Inquiry ... "

                        Dim CurTitleNam As String = " Purchase Inquiry"
                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 29 'Purchase Inquiry
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Purchase Inquiry"
                        JournNoGen = "PI "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 29 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 29 And TableID = 2 And CompanyID = " & MyCompanyID
                        'End If

                        Me.Text = " Purchase Orders"
                        Me.dgridJournalNo.HeaderText = "PO No"





                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()

                        Me.SplitContainer1.Panel2Collapsed = False

                End Select

                Call Naming()
                'Call FillUsers()
                'Call FillTransactionName()
                Call CalculateTotals()
                Me.SplitContainer1.Panel2Collapsed = False

            ElseIf TransTypeID = 0 Then

                MainMDI.StatusLabel.Text = "All Transactions ... "

                Dim CurTitleNam As String = " All Transactions"
                Me.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

                Call Filter()
                Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID
                '   Me.JournalBindingSource.Filter = "Active = 1 And CompanyID = " & MyCompanyID

                Call Naming()
                ' 'Call FillUsers()
                'Call FillTransactionName()
                Call CalculateTotals()
                Call FillTransactionName()

                Me.Text = " All Transactions"
                Me.dgridJournalNo.HeaderText = "Transactions No"

                Me.dgridTotalAmt.HeaderText = "Total Amount"
                Me.dgridCredits.Visible = True
                Me.dgridCreditsBF.Visible = True

                Me.SplitContainer1.Panel2Collapsed = True

            End If

            'Added Comments/Review each transaction -Editable/Able for new on JournalDialog

            Me.AddButton.Visible = True
            Me.CloneButton.Visible = False

            Call LoadPayeeList(TransTypeID)

            Call GetSerialNo()
        End If

        'Me.CurrencyIDComboBox.SelectedIndex = -1
        'Me.CurrencyIDComboBox.Text = "-Filter Currency-"


    End Sub

    Private Sub JournalList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        FrmShown = True
        'Call DgridColor()
        'If Me.JournalDataGridView.RowCount = 0 Then Me.ReverseButton.Enabled = False
        'Me.JournalDataGridView.Focus()
        isThermal = False
        Me.PrinterButton.BackColor = Color.Teal

        If _SearchJournalID > 0 Then
            Call LoadTransActions()

        End If
        'Call Naming()
    End Sub

    Private Sub JournalList_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SizeChanged

        'Call DgridColor()
        'Call Naming()
        'Call GetSerialNo()
    End Sub


    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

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

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Not CoProductID = 2 Then
            If Me.JournalDataGridView.RowCount = 0 Then
                NoRecordMessage()
            Else

                Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
                Dim MyTransAct As Integer = Me.JournalDataGridView.CurrentRow.Cells(dActID).Value
                Dim MyTransClass As Integer = Me.JournalDataGridView.CurrentRow.Cells(dClassID).Value
                Dim MySupplier As Integer = Me.JournalDataGridView.CurrentRow.Cells(dSuppilerID).Value
                Dim MyCustomer As Integer = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                Dim MyDepositTo As Integer = Me.JournalDataGridView.CurrentRow.Cells(dDepositToID).Value
                Dim MyPymtMtd As Integer = Me.JournalDataGridView.CurrentRow.Cells(dPymtMtdID).Value
                Dim TblID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTableID.DisplayIndex).Value
                Dim isTransferred As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisTransferred.DisplayIndex).Value
                Dim isReconciled As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridReconciled.DisplayIndex).Value

                If isTransferred Or isReconciled Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "The Record is locked for editing....contact system adimn"

                    Exit Sub

                End If
                isApproved = Me.JournalDataGridView.CurrentRow.Cells(dApproved).Value
                Me._jTableID = TblID
                _TableID = Me._jTableID
                _TransType = Me._jTransType
                _JCrDrID = Me._jJCrDrID
                _JDCrDrID = Me._jJDCrDrID
                _Posting = Me._jPosting
                _ClosedFY = Me._jClosedFY
                Journ = Me.jJourn
                JournNoGen = Me.jJournNoGen

                chPayeeID = Me.JournalDataGridView.CurrentRow.Cells(dNameID).Value
                chPayeeTyp = Me.JournalDataGridView.CurrentRow.Cells(ClientID).Value

                Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
                Call RefreshJournalList()
                Call Naming()
                If _SearchJournalID > 0 Then Me.Dispose()
                _SearchJournalID = 0
                'Call FillUsers()
                'Call FillTransactionName()
            End If
        Else
            If LoginGroupID = 5 Then 'Finace
                If Me.JournalDataGridView.RowCount = 0 Then
                    NoRecordMessage()
                Else

                    Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
                    Dim MyTransAct As Integer = Me.JournalDataGridView.CurrentRow.Cells(dActID).Value
                    Dim MyTransClass As Integer = Me.JournalDataGridView.CurrentRow.Cells(dClassID).Value
                    Dim MySupplier As Integer = Me.JournalDataGridView.CurrentRow.Cells(dSuppilerID).Value
                    Dim MyCustomer As Integer = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                    Dim MyDepositTo As Integer = Me.JournalDataGridView.CurrentRow.Cells(dDepositToID).Value
                    Dim MyPymtMtd As Integer = Me.JournalDataGridView.CurrentRow.Cells(dPymtMtdID).Value
                    Dim TblID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTableID.DisplayIndex).Value
                    Dim AmtDue As Double = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridAmtDue.DisplayIndex).Value
                    Dim isPaid As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisPaid.DisplayIndex).Value
                    isApproved = Me.JournalDataGridView.CurrentRow.Cells(dApproved).Value
                    Dim TTypeID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTransTypeID.DisplayIndex).Value
                    Dim TotAmt As Double = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTotalAmt.DisplayIndex).Value
                    Dim isTransferred As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisTransferred.DisplayIndex).Value

                    If isTransferred Then
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "The Record is locked for editing....contact system adimn"

                        Exit Sub

                    End If

                    If isApproved Then
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "The Transaction seleccted had been Approved, You are unable to Edit it"
                    Else
                        Me._jTableID = TblID
                        _TableID = Me._jTableID
                        _TransType = Me._jTransType
                        _JCrDrID = Me._jJCrDrID
                        _JDCrDrID = Me._jJDCrDrID
                        _Posting = Me._jPosting
                        _ClosedFY = Me._jClosedFY
                        Journ = Me.jJourn
                        JournNoGen = Me.jJournNoGen

                        chPayeeID = Me.JournalDataGridView.CurrentRow.Cells(dNameID).Value
                        chPayeeTyp = Me.JournalDataGridView.CurrentRow.Cells(ClientID).Value

                        'If its a invoice /Rceived bills /Paybill then check if already pad

                        If _TransType = 4 Or _TransType = 1 Or _TransType = 3 Or _TransType = 5 Then
                            If Not AmtDue = TotAmt Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Transaction seleccted had been Paid, Reverse the Payments before doing the Editing"
                            Else
                                Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)

                            End If
                        Else
                            Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)

                        End If
                        Call RefreshJournalList()

                        Call Naming()


                        'Call FillUsers()
                        'Call FillTransactionName()
                    End If
                End If
            Else
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Contact the Finance Department for Editing"
            End If
        End If

    End Sub

    Private Sub JournalDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles JournalDataGridView.CellClick
        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Dim TransTypeID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTransTypeID.DisplayIndex).Value

            If Me.TransactionTypeComboBox.SelectedIndex = -1 Or Me.TransactionTypeComboBox.SelectedIndex = 0 Then

                If _SearchJournalID = 0 Then
                    Me.EditButton.Enabled = False
                    Me.CloneButton.Enabled = False
                    Me.DeleteButton.Enabled = False

                End If

            Else

                If TransTypeID = 5 Or TransTypeID = 16 Then
                    Me.EditButton.Enabled = False
                    Me.CloneButton.Enabled = False
                    Me.DeleteButton.Enabled = False
                End If
            End If

            'Added Code here        
            If Me.JournalDataGridView.CurrentRow.Cells(Me.dgridisReversed.DisplayIndex).Value Or Me.JournalDataGridView.CurrentRow.Cells(Me.dgridisReverse.DisplayIndex).Value Then
                Me.ReverseButton.Enabled = False
            Else
                Me.ReverseButton.Enabled = True
            End If

            Call CheckControls(TransTypeID)
            Dim isTransferred As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisTransferred.DisplayIndex).Value
            Dim isReconciled As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridReconciled.DisplayIndex).Value

            If isTransferred Or isReconciled Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "The Record is locked for editing....contact system adimn"
                Me.DeleteButton.Enabled = False

                Exit Sub

            End If
        End If
    End Sub

    Private Sub JournalDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles JournalDataGridView.CellContentClick

        Dim isTransferred As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisTransferred.DisplayIndex).Value
        Dim isReconciled As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridReconciled.DisplayIndex).Value

        If isTransferred Or isReconciled Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "The Record is locked for editing....contact system adimn"
            Me.DeleteButton.Enabled = False

            Exit Sub

        End If

    End Sub

    Private Sub JournalDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles JournalDataGridView.CellDoubleClick

        If Me.EditCheckBox.Checked Then Exit Sub

        If Not CoProductID = 2 Then
            If Me.JournalDataGridView.RowCount = 0 Then
                NoRecordMessage()
            Else

                Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
                Dim MyTransAct As Integer = Me.JournalDataGridView.CurrentRow.Cells(dActID).Value
                Dim MyTransClass As Integer = Me.JournalDataGridView.CurrentRow.Cells(dClassID).Value
                Dim MySupplier As Integer = Me.JournalDataGridView.CurrentRow.Cells(dSuppilerID).Value
                Dim MyCustomer As Integer = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                Dim MyDepositTo As Integer = Me.JournalDataGridView.CurrentRow.Cells(dDepositToID).Value
                Dim MyPymtMtd As Integer = Me.JournalDataGridView.CurrentRow.Cells(dPymtMtdID).Value
                Dim TblID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTableID.DisplayIndex).Value

                isApproved = Me.JournalDataGridView.CurrentRow.Cells(dApproved).Value
                Dim isTransferred As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisTransferred.DisplayIndex).Value
                Dim isReconciled As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridReconciled.DisplayIndex).Value

                If isTransferred Or isReconciled Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "The Record is locked for editing....contact system adimn"
                    Me.DeleteButton.Enabled = False

                    Exit Sub

                End If

                Me._jTableID = TblID
                _TableID = Me._jTableID
                _TransType = Me._jTransType
                _JCrDrID = Me._jJCrDrID
                _JDCrDrID = Me._jJDCrDrID
                _Posting = Me._jPosting
                _ClosedFY = Me._jClosedFY
                Journ = Me.jJourn
                JournNoGen = Me.jJournNoGen

                chPayeeID = Me.JournalDataGridView.CurrentRow.Cells(dNameID).Value
                chPayeeTyp = Me.JournalDataGridView.CurrentRow.Cells(ClientID).Value

                Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
                Call RefreshJournalList()
                Call Naming()
                If _SearchJournalID > 0 Then Me.Dispose()

                'Call FillUsers()
                'Call FillTransactionName()
            End If
        Else
            If LoginGroupID = 5 Then 'Finace
                If Me.JournalDataGridView.RowCount = 0 Then
                    NoRecordMessage()
                Else

                    Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
                    Dim MyTransAct As Integer = Me.JournalDataGridView.CurrentRow.Cells(dActID).Value
                    Dim MyTransClass As Integer = Me.JournalDataGridView.CurrentRow.Cells(dClassID).Value
                    Dim MySupplier As Integer = Me.JournalDataGridView.CurrentRow.Cells(dSuppilerID).Value
                    Dim MyCustomer As Integer = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                    Dim MyDepositTo As Integer = Me.JournalDataGridView.CurrentRow.Cells(dDepositToID).Value
                    Dim MyPymtMtd As Integer = Me.JournalDataGridView.CurrentRow.Cells(dPymtMtdID).Value
                    Dim TblID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTableID.DisplayIndex).Value
                    Dim AmtDue As Double = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridAmtDue.DisplayIndex).Value
                    Dim isPaid As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisPaid.DisplayIndex).Value
                    isApproved = Me.JournalDataGridView.CurrentRow.Cells(dApproved).Value
                    Dim TTypeID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTransTypeID.DisplayIndex).Value
                    Dim TotAmt As Double = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTotalAmt.DisplayIndex).Value
                    Dim isTransferred As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisTransferred.DisplayIndex).Value

                    If isTransferred Then
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "The Record is locked for editing....contact system adimn"

                        Exit Sub

                    End If


                    If isApproved Then
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "The Transaction seleccted had been Approved, You are unable to Edit it"
                    Else
                        Me._jTableID = TblID
                        _TableID = Me._jTableID
                        _TransType = Me._jTransType
                        _JCrDrID = Me._jJCrDrID
                        _JDCrDrID = Me._jJDCrDrID
                        _Posting = Me._jPosting
                        _ClosedFY = Me._jClosedFY
                        Journ = Me.jJourn
                        JournNoGen = Me.jJournNoGen

                        chPayeeID = Me.JournalDataGridView.CurrentRow.Cells(dNameID).Value
                        chPayeeTyp = Me.JournalDataGridView.CurrentRow.Cells(ClientID).Value

                        'If its a invoice /Rceived bills /Paybill then check if already pad

                        If _TransType = 4 Or _TransType = 1 Or _TransType = 3 Or _TransType = 5 Then
                            If Not AmtDue = TotAmt Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Transaction seleccted had been Paid, Reverse the Payments before doing the Editing"
                            Else
                                Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)

                            End If
                        Else
                            Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)

                        End If
                        Call RefreshJournalList()

                        Call Naming()
                    End If
                End If
            Else
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Contact the Finance Department for Editing"
            End If
        End If

    End Sub



    Private Sub JournalDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles JournalDataGridView.CellEnter

        If Me.JournalDataGridView.CurrentRow.Cells(Me.dgridLocked.DisplayIndex).Value = True Then
            Me.EditButton.Enabled = False
            Me.CloneButton.Enabled = False
            Me.DeleteButton.Enabled = False
        Else
            Me.EditButton.Enabled = True
            Me.CloneButton.Enabled = True
            Me.DeleteButton.Enabled = True
        End If

        If Me.JournalDataGridView.CurrentRow.Cells(Me.dgridisReversed.DisplayIndex).Value Or Me.JournalDataGridView.CurrentRow.Cells(Me.dgridisReverse.DisplayIndex).Value And Me.JournalDataGridView.CurrentRow.Cells(Me.dgvApproved.DisplayIndex).Value = False Then
            Me.ReverseButton.Enabled = False
        Else
            Me.ReverseButton.Enabled = True
        End If

        If _jTransType = 3 Or _jTransType = 5 Then
            If Me.JournalDataGridView.CurrentRow.Cells(Me.dgridisReverse.DisplayIndex).Value Then
                Me.ViewButton.Enabled = False
                Me.ExportButton.Enabled = False
                Me.PrintButton.Enabled = False
            Else
                Me.ViewButton.Enabled = True
                Me.ExportButton.Enabled = True
                Me.PrintButton.Enabled = True
            End If
        End If


    End Sub

    Private Sub JournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles JournalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Ready..."
    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
            Dim MyTransAct As Integer = Me.JournalDataGridView.CurrentRow.Cells(dActID).Value
            Dim MyTransClass As Integer = Me.JournalDataGridView.CurrentRow.Cells(dClassID).Value
            Dim MySupplier As Integer = Me.JournalDataGridView.CurrentRow.Cells(dSuppilerID).Value
            Dim MyCustomer As Integer = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyDepositTo As Integer = Me.JournalDataGridView.CurrentRow.Cells(dDepositToID).Value
            Dim MyPymtMtd As Integer = Me.JournalDataGridView.CurrentRow.Cells(dPymtMtdID).Value

            _TableID = Me._jTableID
            _TransType = Me._jTransType
            _JCrDrID = Me._jJCrDrID
            _JDCrDrID = Me._jJDCrDrID
            _Posting = Me._jPosting
            _ClosedFY = Me._jClosedFY
            Journ = Me.jJourn
            JournNoGen = Me.jJournNoGen

            chPayeeID = Me.JournalDataGridView.CurrentRow.Cells(dNameID).Value
            chPayeeTyp = Me.JournalDataGridView.CurrentRow.Cells(ClientID).Value

            Call CloneJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Not CoProductID = 2 Then
            If Me.JournalDataGridView.RowCount = 0 Then
                NoRecordMessage()
            Else

                Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value

                Call DeleteJournal(MyID)
                Call RefreshJournalList()
                Call Naming()
            End If
        Else
            If LoginGroupID = 5 Then 'Finance
                If Me.JournalDataGridView.RowCount = 0 Then
                    NoRecordMessage()
                Else
                    Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
                    Dim AmtDue As Double = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridAmtDue.DisplayIndex).Value
                    Dim isPaid As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisPaid.DisplayIndex).Value
                    Dim TTypeID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTransTypeID.DisplayIndex).Value
                    Dim TotAmt As Double = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTotalAmt.DisplayIndex).Value
                    Dim isTransferred As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvisTransferred.DisplayIndex).Value

                    If isTransferred Then
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "The Record is locked for editing....contact system adimn"

                        Exit Sub

                    End If
                    _TransType = Me._jTransType

                    If _TransType = 4 Or _TransType = 1 Or _TransType = 3 Or _TransType = 5 Then
                        If Not AmtDue = TotAmt Then
                            System.Console.Beep()
                            MainMDI.StatusLabel.Text = "The Transaction seleccted had been Paid, Reverse the Payments before DELETING"
                        Else
                            Call DeleteJournal(MyID)

                        End If
                    Else
                        Call DeleteJournal(MyID)

                    End If
                    Call RefreshJournalList()
                    Call Naming()
                End If
            Else
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Contact the Finance Department"
            End If

        End If


    End Sub

    Private Sub ViewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewButton.Click

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            MainMDI.StatusLabel.Text = "Please wait ..."
            Me.Cursor = Cursors.WaitCursor
            '   isMakePurchase = False
            rptMyID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
            MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyTableID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTableID.DisplayIndex).Value
            If MyTableID = 2 Then
                MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dSuppilerID).Value
            End If
            _jTransType = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTransTypeID.DisplayIndex).Value

            'Check what is selected in the Combobox
            If Me.PayeeIDComboBox.SelectedIndex = 0 Then 'MemberID
                rptCsSupplierID = 0
            Else
                rptCsSupplierID = GetCurrentPayeeID()
            End If

            ' rptCsSupplierID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridNameID.DisplayIndex).Value
            _jTransTypeRpt = _jTransType
            Select Case _jTransType

                Case 1 'Invoice Customer

                    CshaleChecked = False
                    frmCustomerInvoice.Close()
                    If MyTableID = 1 Then
                        rptTitle = "Customer Invoice"
                        rptJournNo = "Invoice No:"
                    Else
                        rptTitle = "Donor Obligation Invoice"
                        rptJournNo = "Obligation No:"
                    End If

                    ''call the form with the report-+*
                    If MyTableID = 1 Then frmCustomerInvoice.Text = " Customer Invoice" Else frmCustomerInvoice.Text = " Donor Invoice"
                    Call OpenChildForm(frmCustomerInvoice)

                Case 13
                    frmCustomerInvoice.Close()
                    rptTitle = "Employee Items Issuance"
                    rptJournNo = "Issuance No:"

                    ''call the form with the report-+*
                    frmCustomerInvoice.Text = " Employee Items Issuance"
                    Call OpenChildForm(frmCustomerInvoice)

                Case 2 'Issue PO
                    RcV = False
                    rptTitle = "Purchase Order"
                    rptJournNo = "PO No:"

                    frmSupplierItemReceipt.Close()

                    ''call the form with the report
                    frmSupplierItemReceipt.Text = " Purchase Order"
                    Call OpenChildForm(frmSupplierItemReceipt)

                Case 3, 30 'Make Payment

                    Dim frm As New MainMDI
                    frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                    Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & rptMyID).Length
                    If MyCount > 0 Then
                        frmSupplierPayment.Close()
                        Call OpenChildForm(frmSupplierPayment)
                    Else
                        'frmSupplierAdvancePymt.Close()
                        'Call OpenChildForm(frmSupplierAdvancePymt)
                        frmSupplierPayment.Close()
                        Call OpenChildForm(frmSupplierPayment)

                    End If

                Case 4 'Receive Bill



                Case 5 'Recieve Payment

                    Dim frm As New MainMDI
                    frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                    Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & rptMyID).Length

                    '   rptMyID = 0

                    'If MyCount > 0 Then
                    frmCustomerPayment.Close()
                    Call OpenChildForm(frmCustomerPayment)
                    'Else
                    '    frmCustomerAdvancePymt.Close()
                    '    Call OpenChildForm(frmCustomerAdvancePymt)
                    'End If

                Case 6 'Receive Items

                    rptTitle = "Item Receipt"
                    rptJournNo = "Ref No:"

                    frmSupplierItemReceipt.Close()

                    ''call the form with the report
                    frmSupplierItemReceipt.Text = " Item Receipt"
                    Call OpenChildForm(frmSupplierItemReceipt)


                Case 7 'Receive Sales Order

                    rptTitle = "Customer Sales Order"
                    rptJournNo = "Ref No:"
                    CshaleChecked = False

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Customer Sales Order"
                    Call OpenChildForm(frmCustomerInvoice)

                Case 8 'Cash Sales

                    rptTitle = "Customer Cash Sales"
                    rptJournNo = "Ref No:"
                    isCOPY = True
                    CshaleChecked = True
                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Customer Cash Sales"
                    Call OpenChildForm(frmCustomerInvoice)

                    'Call PrintSetting()

                    'If PrintSet = True Then 'print settings is True i.e OK

                    '    Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
                    '    Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
                    '    Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
                    '    Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
                    '    Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
                    '    Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
                    '    Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
                    '    Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
                    '    Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
                    '    Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
                    '    Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
                    '    Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
                    '    rptSection = "CASH SALES"

                    '    'Instantiate the Report
                    '    Dim cryRpt As New crPOSCashSale2
                    '    'Dim cryRpt As New crCashSaleBill
                    '    'Set the Report Document Datasource 
                    '    cryRpt.SetDataSource(Me.MyDataSet)
                    '    'Assign Parameters
                    '    cryRpt.SetParameterValue("JournalID", rptMyID)
                    '    cryRpt.SetParameterValue("SectionNo", rptSection)
                    '    cryRpt.PrintOptions.PrinterName = PrinterName
                    '    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)


                    'End If

                Case 9 'Bank Deposit


                Case 10 'Bank Transfer


                Case 11 'Issue Credit Memo

                    rptTitle = "Credit Memo"
                    rptJournNo = "Credit No:"
                    CshaleChecked = False

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Credit Memo"
                    Call OpenChildForm(frmCustomerInvoice)
                Case 33
                    rptTitle = " Employee Items Returns"
                    rptJournNo = "Returns/Issuance No:"
                    CshaleChecked = False

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Employee Items Returns"
                    Call OpenChildForm(frmCustomerInvoice)
                Case 12 'Debit Memo

                    rptTitle = "Debit Memo"
                    rptJournNo = "Debit No:"

                    frmSupplierItemReceipt.Close()

                    ''call the form with the report
                    frmSupplierItemReceipt.Text = " Debit Memo"
                    Call OpenChildForm(frmSupplierItemReceipt)

                Case 13 'Stock Issuance


                Case 14 'Cash Purchase
                    isMakePurchase = True

                    frmSupplierItemReceipt.Close()
                    ''call the form with the report
                    frmSupplierItemReceipt.Text = " Direct Expenses"
                    Call OpenChildForm(frmSupplierItemReceipt)


                Case 15 'Direct Debit


                Case 16 'Capitalisation


                Case 17 'Amortisation


                Case 18 'Bank Charges


                Case 19 'Bank Interest


                Case 20 'Issue Quotation

                    rptTitle = "Customer Quotation"
                    rptJournNo = "Ref No:"
                    CshaleChecked = False

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Customer Quotation"
                    Call OpenChildForm(frmCustomerInvoice)


                Case 21 'Write Cheque




                Case 22

                    frmCustomerRefund.Close()
                    ''call the form with the report
                    Call OpenChildForm(frmCustomerRefund)

                Case 23

                    frmSupplierRefund.Close()
                    ''call the form with the report
                    Call OpenChildForm(frmSupplierRefund)

                Case 29

                    rptMyID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
                    rptJournNo = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalNo.DisplayIndex).Value

                    'Check If the Inquiry is already Converted
                    'Check in the JournalBs if the Quants is >< 0
                    ' Call GetQuants(29)

                    'frmPurchaseInquiry.Close()
                    'Call OpenChildForm(frmPurchaseInquiry)

                    'System.Console.Beep()
                    'MainMDI.StatusLabel.Text = "The Inquiry had been Converted to a Purchase Order!!"

            End Select

            MainMDI.StatusLabel.Text = "Ready"
            Me.Cursor = Cursors.Default

        End If

    End Sub

    Dim Quants As Integer = 0

    Private Sub GetQuants(ByVal JournalID As Integer)

        If con.State = ConnectionState.Closed Then con.Open()
        Dim CrDr As OleDbDataReader = Nothing
        Dim myCrRows As New OleDbCommand
        Dim CrQuery As String = ""

        CrQuery = "SELECT TransTypeID FROM JournalBS WHERE TransTypeID = " & JournalID

        myCrRows.CommandText = CrQuery
        myCrRows.Connection = con
        CrDr = myCrRows.ExecuteReader()

        Do While CrDr.Read()
            If Not CrDr("TransTypeID") Is DBNull.Value Then Quants = CrDr("TransTypeID")
            Exit Do
        Loop

        If Not CrDr Is Nothing Then If Not CrDr.IsClosed Then CrDr.Close()
    End Sub

    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintButton.Click

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyInt As Integer = 0
            Dim MyRows As Integer = Me.JournalDataGridView.RowCount
            Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value

            'Added for the different NameIDs
            Dim MyNamedID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridNameID.DisplayIndex).Value
            _jTransType = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTransTypeID.DisplayIndex).Value

            If Me.PayeeIDComboBox.SelectedIndex = 0 Then 'MemberID
                rptCsSupplierID = 0
            Else
                rptCsSupplierID = GetCurrentPayeeID()
            End If
            Dim rptTitle As String
            Dim rptJournNo As String

            Call PrintSetting()

            If PrintSet = True Then 'print settings is True i.e OK

                MainMDI.StatusLabel.Text = "Printing ..."

                Me.Cursor = Cursors.WaitCursor
                Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
                Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
                Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
                Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
                Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
                Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
                Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
                Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
                Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
                Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
                Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
                Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
                Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
                Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)

                _jTransTypeRpt = _jTransType

                Select Case _jTransType

                    'Fill all Table Adapters Related to the Report

                    Case 1 'Invoice Customer

                        rptTitle = "Customer Invoice"
                        rptJournNo = "Invoice No:"


                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value

                        If MySelectID <> 1 Then Call GetTaxStatus(MySelectID) Else TaxStatus = False
                        TaxStatus = True 'Done for the reports

                        If isThermal = True Then
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters

                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            'cryRpt.SetParameterValue("CompanyID", MyCompanyID)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
                        Else
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoice
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters

                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            'cryRpt.SetParameterValue("CompanyID", MyCompanyID)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
                        End If

                    Case 13

                        rptTitle = "Employee Item Issuance"
                        rptJournNo = "Issuance No:"

                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                        'Instantiate the Report
                        Dim cryRpt As New crItemIssuance
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters

                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)
                        'cryRpt.SetParameterValue("CompanyID", MyCompanyID)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
                    Case 2 'Issue PO

                        rptTitle = "Purchase Order"
                        rptJournNo = "PO No:"

                        'Instantiate the Report
                        Dim cryRpt As New crSupplierItemReceipt
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)


                    Case 3 'Make Payment

                        Dim frm As New MainMDI
                        frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                        Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & rptMyID).Length
                        If MyCount > 0 Then

                            'Instantiate the Report
                            Dim cryRpt As New crSupplierPayment
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters

                            cryRpt.SetParameterValue("SupplierID", rptCsSupplierID)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        Else

                            'Instantiate the Report
                            Dim cryRpt As New crSupplierPayment
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("SupplierID", rptCsSupplierID)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        End If

                    Case 4 'Receive Bill

                    Case 5 'Recieve Payment

                        Dim frm As New MainMDI
                        frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                        Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & rptMyID).Length

                        If isThermal Then

                            'Instantiate the Report
                            Dim cryRpt As New crCustomerPaymentPOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            rptMyID = 0
                            cryRpt.SetParameterValue("JournalID", MyID)
                            ' cryRpt.SetParameterValue("CustomerID", rptCsSupplierID)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)


                        Else

                            'Instantiate the Report
                            ' Dim cryRpt As New crCustomerAdvancePymt
                            Dim cryRpt As New crCustomerPayment
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)


                        End If

                    Case 6 'Receive Items

                        rptTitle = "Item Receipt"
                        rptJournNo = "Ref No:"

                        'Instantiate the Report
                        Dim cryRpt As New crSupplierItemReceipt
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)


                    Case 7 'Receive Sales Order

                        rptTitle = "Customer Sales Order"
                        rptJournNo = "Ref No:"


                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value

                        Call GetTaxStatus(MySelectID)
                        TaxStatus = True 'Done for the reports

                        If isThermal = True Then
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        Else
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoice
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
                        End If

                    Case 8 'Cash Sales

                        rptTitle = "Member Collections"
                        rptJournNo = "Ref No:"

                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value

                        Call GetTaxStatus(MySelectID)
                        TaxStatus = True 'Done for the reports

                        If isThermal = True Then
                            'rptSection = "Cashier"

                            'Dim TransactionDT As DataTable = Nothing
                            'Dim CompanyDataSet As DataTable = Nothing
                            'Dim ds As DataSet = Nothing
                            'Dim TypeFilt As String = "JournalID = " & MyID
                            'Dim cryRpt As New crPOSCashSale2

                            'Dim rec As String = String.Empty
                            'rec = "CompanyID = 1"
                            'CompanyDataSet = GetDataTable("Companyinfo", "*", {rec}, , , , , {"CompanyID", "LastUpdated"})
                            'TransactionDT = GetDataTable("POSSaleQ", "*", {TypeFilt, "TaxAmt > -1"}, , , , , {"JournalID", "ItemName"})

                            'ds = New DataSet()
                            'ds.Tables.Add(TransactionDT)
                            'ds.Tables.Add(CompanyDataSet)
                            'ds.WriteXmlSchema("crPOSCashSale2.xml")

                            ''Declare a variable of the type Dataset
                            'cryRpt.SetDataSource(ds)
                            'cryRpt.SetParameterValue("SectionNo", rptSection)
                            'cryRpt.PrintOptions.PrinterName = PrinterName
                            'cryRpt.PrintToPrinter(1, False, sPage, ePage)
                            'MainMDI.StatusLabel.Text = "Print Successful"
                            rptTitle = "Tithes & Offerings Receipt"
                            rptJournNo = "Receipt No:"
                            rptMyID = MyID

                            'Fill all Table Adapters Related to the Report
                            Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
                            Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
                            Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
                            Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
                            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
                            Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
                            Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
                            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
                            Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
                            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
                            Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
                            Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
                            Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
                            Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
                            Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
                            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

                            'Declare the Report Document to bind the Embedded Report
                            Dim cryRpt As New crCustomerInvoicePOS

                            'Declare a variable of the type Dataset
                            cryRpt.SetDataSource(Me.MyDataSet)
                            'Set the report parameters to the report Document
                            cryRpt.SetParameterValue("JournalID", rptMyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.SetParameterValue("CompanyID", MyCompanyID)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        Else

                            ''Instantiate the Report
                            'Dim cryRpt As New crCustomerInvoice
                            ''Declare a variable of the type Dataset
                            'Dim myDataset As DataSet
                            ''Assign the declared Dataset to Reportform Dataset
                            'myDataset = Me.MyDataSet
                            ''Set the Report Document Datasource 
                            'cryRpt.SetDataSource(myDataset)
                            ''Assign Parameters

                            'cryRpt.SetParameterValue("JournalID", MyID)
                            'cryRpt.SetParameterValue("rptTitle", rptTitle)
                            'cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            ''cryRpt.SetParameterValue("CompanyID", MyCompanyID)

                            'cryRpt.PrintOptions.PrinterName = PrinterName
                            'cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
                            'rptTitle = "Tithes & Offerings Receipt"
                            'rptJournNo = "Receipt No:"
                            'rptMyID = MyID
                            rptTitle = "Tithes & Offerings Receipt"
                            rptJournNo = "Receipt No:"
                            rptMyID = MyID

                            'Fill all Table Adapters Related to the Report
                            Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
                            Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
                            Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
                            Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
                            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
                            Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
                            Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
                            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
                            Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
                            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
                            Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
                            Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
                            Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
                            Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
                            Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
                            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

                            'Declare the Report Document to bind the Embedded Report
                            Dim cryRpt As New crCustomerInvoicePOS

                            'Declare a variable of the type Dataset
                            cryRpt.SetDataSource(Me.MyDataSet)
                            'Set the report parameters to the report Document
                            cryRpt.SetParameterValue("JournalID", rptMyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.SetParameterValue("CompanyID", MyCompanyID)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)


                        End If


                    Case 9 'Bank Deposit


                    Case 10 'Bank Transfer


                    Case 11 'Issue Credit Memo

                        rptTitle = "Credit Memo"
                        rptJournNo = "Credit No:"

                        'GetCustomerTax Status
                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value

                        Call GetTaxStatus(MySelectID)

                        TaxStatus = True 'Done for the reports

                        If isThermal = True Then

                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        Else
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoice
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        End If
                    Case 33
                        rptTitle = "Employee Items Returns"
                        rptJournNo = "Returns No:"

                        'GetCustomerTax Status
                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value

                        'Instantiate the Report
                        Dim cryRpt As New crItemIssuance
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    Case 12 'Debit Memo

                        rptTitle = "Debit Memo"
                        rptJournNo = "Debit No:"

                        'Instantiate the Report
                        Dim cryRpt As New crSupplierItemReceipt
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    Case 13 'Stock Issuance


                    Case 14 'Cash Purchase

                        'Instantiate the Report
                        Dim cryRpt As New crCashPurchaseReceipt
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    Case 15 'Direct Debit


                    Case 16 'Capitalisation


                    Case 17 'Amortisation


                    Case 18 'Bank Charges


                    Case 19 'Bank Interest


                    Case 20 'Issue Quotation

                        rptTitle = "Customer Quotation"
                        rptJournNo = "Ref No:"
                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                        Call GetTaxStatus(MySelectID)
                        TaxStatus = True 'Done for the reports

                        If isThermal = True Then
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
                        Else
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoice
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
                        End If


                    Case 21 'Write Cheque

                    Case 22

                        'Instantiate the Report
                        Dim cryRpt As New crCustomerRefund
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)


                    Case 23

                        'Instantiate the Report
                        Dim cryRpt As New crSupplierRefund
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)


                End Select

                MainMDI.StatusLabel.Text = "Print Successful"
                Me.Cursor = Cursors.Default

                'Call FillUsers()
                Call Naming()

            End If

        End If

    End Sub

    Private Function FormatSQL(ByVal mySQL As String) As String

        Dim newSQL As String = String.Empty
        Dim field As String = String.Empty
        Dim oper As String = String.Empty
        Dim val As String = String.Empty

        Try
            If mySQL.Contains("|") Then
                Dim orSQL() As String = UCase(mySQL).Split("|")
                Dim isAdd As Boolean = False
                For Each oSql As String In orSQL
                    If oSql.Trim = "" Then Continue For
                    oSql = UCase(oSql).Replace("OR>", "").Trim
                    If UCase(oSql).Contains(" AND ") Then
                        oSql = UCase(oSql).Replace(" AND ", " & ").Trim
                        isAdd = True
                        Dim andSQL As String() = oSql.Split("&")
                        For Each aSQL As String In andSQL
                            If aSQL.Trim = "" Then Continue For
                            field = aSQL.Trim.Substring(0, aSQL.Trim.IndexOf(" ")).Trim
                            oper = aSQL.Replace(field, "").Trim.Substring(0, aSQL.Replace(field, "").Trim.IndexOf(" ")).Trim
                            val = aSQL.Replace(field, "").Replace(oper, "").Trim

                            'add [] if not supplied by user'Corrects field that are keywords or have spaces
                            If Not field.Contains("[") Then field = "[" & field & "]"
                            'add '' if missing in string val
                            If oper = "LIKE" Then If Not val.StartsWith("'") And val.EndsWith("'") Then val = "'" & val & "'"

                            If newSQL = "" Then newSQL = field & " " & oper & " " & val Else newSQL &= " AND " & field & " " & oper & " " & val

                        Next

                    End If

                    If Not isAdd Then
                        field = oSql.Substring(0, oSql.IndexOf(" ")).Trim
                        oper = oSql.Replace(field, "").Trim.Substring(0, oSql.Replace(field, "").Trim.IndexOf(" ")).Trim
                        val = oSql.Replace(field, "").Replace(oper, "").Trim
                        'add [] if not supplied by user'Corrects field that are keywords or have spaces
                        If Not field.Contains("[") Then field = "[" & field & "]"
                        'add '' if missing in string val
                        If oper = "LIKE" Then If Not val.StartsWith("'") And val.EndsWith("'") Then val = "'" & val & "'"
                    Else
                        isAdd = True
                    End If

                    If newSQL = "" Then newSQL = field & " " & oper & " " & val Else newSQL &= " OR " & field & " " & oper & " " & val

                Next

            Else
                If mySQL.StartsWith("'") Or mySQL.StartsWith("#") Then
                    newSQL = mySQL
                Else
                    field = mySQL.Substring(0, mySQL.IndexOf(" ")).Trim
                    oper = mySQL.Replace(field, "").Trim.Substring(0, mySQL.Replace(field, "").Trim.IndexOf(" ")).Trim
                    val = mySQL.Replace(field, "").Replace(oper, "").Trim
                    'add [] if not supplied by user'Corrects field that are keywords or have spaces
                    If Not field.Contains("[") Then
                        If field.StartsWith("(") Then
                            field = field.Insert(field.LastIndexOf("(") + 1, "[") & "]"
                        Else
                            field = "[" & field & "]"
                        End If
                    End If

                    'add '' if missing in string val
                    If UCase(oper) = "LIKE" Then If Not val.StartsWith("'") And val.EndsWith("'") Then val = "'" & val & "'"

                    If newSQL = "" Then newSQL = field & " " & oper & " " & val Else newSQL &= " OR " & field & " " & oper & " " & val
                End If

            End If

        Catch ex As Exception
            newSQL = ""
        End Try

        Return newSQL

    End Function

    ''' <summary>
    ''' Returns datatable with fields and values of the requested field
    ''' </summary>
    ''' <param name="myTab">TableName</param>
    ''' <param name="rFields">Required Field(s); separate with a comma if multiple, use * if all fields are required</param>
    ''' <param name="Filters">Filtering parameters, eg, MemberID > 1</param>
    ''' <param name="separator">Separator of results, eg, |, !, ~; avoid using commas, ampersand, $, #</param>
    ''' <param name="multipleRows">True = returns arrray of multiple rows; False = returns string of first row</param>
    ''' <param name="rOrderBy">Fields to order by; Separate multiple by commas; Default ASC; Supply DESC if required, eg, FirstName DESC, Surname, Othernames ASC</param>
    ''' <param name="TopRecords">If you want only a subset, eg, Top 10, supply 10</param>
    ''' <param name="Unique">If you want distinct records by the first Field requested, send True; default is False</param>
    ''' <returns>String array of records if multiple; String of records; Separated by Separator if multiple fields</returns>
    ''' <remarks>Error is handled here; Handle your side for nothing or failure</remarks>
    ''' 

    Public Function GetDataTable(ByVal myTab As String, ByVal rFields As String, ByVal Filters() As String,
                                 Optional ByVal GroupBy() As String = Nothing, Optional ByVal Having() As String = Nothing,
                                 Optional ByVal separator As String = "|", Optional ByVal multipleRows As Boolean = True,
                                 Optional ByVal OrderBy As String() = Nothing, Optional ByVal TopRecords As Integer = 0,
                                 Optional ByVal Unique As Boolean = False, Optional ByVal ConString As String = "") As DataTable

        'create the datatable
        Dim dtName As String = myTab
        If myTab.Contains(",") Then
            dtName = myTab.Substring(myTab.IndexOf(",") + 1)
            myTab = myTab.Substring(0, myTab.IndexOf(","))
        End If
        Dim dt As New DataTable(dtName) 'do not add name; it is sent by the calling procedure

        Dim mySQL As String = String.Empty

        Dim ReturnFields As String = String.Empty
        Dim GroupFields As String = String.Empty
        Dim HavingFields As String = String.Empty
        Dim IncSNo As Boolean = False

        If rFields.Trim.Length = 0 Then
            Call ShowErrorForm(Nothing, "Get Field Value Error : Missing required field " & vbLf & myTab)
            Return dt
        End If
        If rFields.Contains("|") Then
            Dim f() As String = rFields.Split("|")
            For Each s As String In f
                If s.Trim.Length = 0 Then Continue For
                If s.Contains("(") AndAlso UCase(s).Contains(" AS ") Then
                    If ReturnFields = "" Then ReturnFields = s.Trim Else ReturnFields &= ", " & s.Trim
                Else
                    If s.Contains(",") Then
                        For Each str As String In s.Split(",")
                            If str.Trim.Length = 0 Then Continue For
                            Dim fld As String = String.Empty
                            If UCase(str).Trim.Contains(" AS ") Then
                                fld = UCase(str).Trim.Substring(UCase(str).Trim.IndexOf(" AS "))
                                str = UCase(str).Trim.Substring(0, UCase(str).Trim.IndexOf(" AS "))
                            End If
                            If Not (str.Contains("(") Or str.Trim = "*") Then If Not str.Trim.StartsWith("[") Then str = "[" & str.Trim & "]"
                            If ReturnFields = "" Then ReturnFields = str.Trim & fld Else ReturnFields &= ", " & str.Trim & fld
                        Next
                    ElseIf s.Trim = "" Then
                        Call ShowErrorForm(Nothing, "Get Field Value Error : Missing required field " & vbLf & myTab)
                        Return dt
                    Else
                        If Not (s.Contains("(") Or s.Contains(")")) Then If Not s.Trim.StartsWith("[") Then s = "[" & s.Trim & "]"
                        If ReturnFields = "" Then ReturnFields = s.Trim Else ReturnFields &= ", " & s.Trim
                    End If
                End If
            Next
        Else
            If rFields.Contains(",") Then
                For Each str As String In rFields.Split(",")
                    If str.Trim.Length = 0 Then Continue For
                    Dim fld As String = String.Empty
                    If UCase(str).Trim.Contains(" AS ") Then
                        fld = UCase(str).Trim.Substring(UCase(str).Trim.IndexOf(" AS "))
                        str = UCase(str).Trim.Substring(0, UCase(str).Trim.IndexOf(" AS "))
                    End If
                    If Not (str.Contains("(") Or str.Trim = "*") Then If Not str.Trim.StartsWith("[") Then str = "[" & str.Trim & "]"
                    If ReturnFields = "" Then ReturnFields = str.Trim & fld Else ReturnFields &= ", " & str.Trim & fld
                Next
            ElseIf rFields.Trim = "" Then
                Call ShowErrorForm(Nothing, "Get Field Value Error : Missing required field " & vbLf & myTab)
                Return dt
            Else
                If rFields <> "*" AndAlso Not (rFields.Contains("(") Or rFields.Contains(")")) Then
                    If Not rFields.Trim.StartsWith("[") Then rFields = "[" & rFields.Trim & "]"
                End If
                If rFields.Trim.Length > 0 Then If ReturnFields = "" Then ReturnFields = rFields Else ReturnFields &= ", " & rFields
            End If
        End If

        ReturnFields = ReturnFields.Trim.Replace(",,", ", ")

        Try

            Dim Distinct As String = String.Empty
            If Unique Then Distinct = "DISTINCT"

            Dim Tops As String = String.Empty
            If TopRecords > 0 Then Tops = "Top " & TopRecords

            If myTab.Trim.StartsWith("[") AndAlso myTab.Trim.EndsWith("]") Then myTab = myTab.Trim Else myTab = "[" & myTab.Trim & "]"
            mySQL = "SELECT " & Distinct & " " & Tops & " " & ReturnFields & " FROM " & myTab

            If Not Filters Is Nothing Then

                Dim ORStart As Integer = -1
                Dim ORSplit As Integer = -1
                Dim ORStop As Integer = -1

                'If Array.BinarySearch(Filters, "|][|") > -1 Then 'deal with the OR statements
                '    ORStart = Array.BinarySearch(Filters, "[|")
                '    ORSplit = Array.BinarySearch(Filters, "|][|")
                '    ORStop = Array.BinarySearch(Filters, "|]")
                '    Dim FilterList As New List(Of String)
                '    FilterList.AddRange(Filters)
                '    FilterList.RemoveAt(ORStart)
                '    FilterList.RemoveAt(ORSplit)
                '    FilterList.RemoveAt(ORStop)
                '    Filters = FilterList.ToArray()
                'End If

                Dim FL As String = String.Empty
                For f As Integer = 0 To Filters.Length - 1
                    If Filters(f) = "" Then Continue For
                    Dim FilterOr() As String = Nothing
                    Filters(f) = Filters(f).Replace(" OR ", "||")
                    If Filters(f).Contains("||") Then
                        FilterOr = Filters(f).Split("||")
                        Dim OrFilter As String = String.Empty
                        For Each Str As String In FilterOr
                            If Str.Trim = "" Then Continue For
                            Str = Str.Replace("(", "").Replace(")", "")
                            Str = FormatSQL(Str.Trim)
                            If OrFilter = "" Then OrFilter = "(" & Str & ")" Else OrFilter &= " OR (" & Str & ")"
                        Next
                        If FL = "" Then FL = OrFilter Else FL &= " AND (" & OrFilter & ")"
                    Else
                        Filters(f) = FormatSQL(Filters(f).Trim)
                        'If f = ORStart Then
                        '    Filters(f) = "(" & Filters(f) 'start OR Statement
                        'ElseIf f = ORSplit Then
                        '    Filters(f) = Filters(f) & ") OR (" 'middle of OR
                        'ElseIf f = ORStop Then
                        '    Filters(f) = Filters(f) & ")"
                        'End If
                        If FL = "" Then FL = "(" & Filters(f) & ")" Else FL &= " AND (" & Filters(f) & ")"
                    End If
                Next

                If FL <> "" Then mySQL &= " WHERE " & FL

            End If

            If GroupBy IsNot Nothing Then

                For Each g As String In GroupBy
                    If g.Contains(",") Then 'remove this part, only works for P&L and Ledger
                        Dim str As String() = g.Split(",")
                        For f As Integer = 0 To str.Length - 1
                            If str(f).Trim = "" Then Continue For
                            If Not str(f).Contains("[") Then str(f) = "[" & str(f).Trim & "]"
                            If GroupFields = "" Then GroupFields = str(f) Else GroupFields &= ", " & str(f)
                        Next
                    Else
                        If Not g.Contains("[") Then g = "[" & g.Trim & "]"
                        If GroupFields = "" Then GroupFields = g Else GroupFields &= ", " & g
                    End If

                Next

            End If

            If Having IsNot Nothing Then
                For f As Integer = 0 To Having.Length - 1
                    If Having(f).Trim = "" Then Continue For
                    Dim str() As String = Having(f).Split(" ")
                    For d As Integer = 0 To str.Length - 1
                        If Not str(0).Trim.Contains("[") Then str(0) = "[" & str(0).Trim & "] " & str(1).Trim
                        If HavingFields = "" Then HavingFields = str(0) Else HavingFields &= ", " & str(0).Trim
                        Exit For
                    Next
                Next
            End If

            If GroupFields <> "" Then mySQL &= vbLf & " GROUP BY " & GroupFields
            If HavingFields <> "" Then mySQL &= vbLf & " HAVING " & HavingFields

            Dim orderedby As String = String.Empty
            If Not OrderBy Is Nothing Then

                For o As Integer = 0 To OrderBy.Length - 1

                    If OrderBy(o).Trim = "" Then Continue For
                    If OrderBy(o).Contains(",") Then
                        For Each order As String In OrderBy(o).Split(",")
                            If order.Trim.Contains(" ") Then
                                Dim orders() As String = order.Split(" ")
                                For d As Integer = 0 To orders.Length - 1
                                    If orders(0).Trim = "" Then Continue For
                                    If Not orders(0).Trim.Contains("[") Then orders(0) = "[" & orders(0).Trim & "] " & orders(1).Trim
                                    If orderedby = "" Then orderedby = orders(0).Trim & " " & orders(1) Else orderedby &= ", " & orders(0).Trim & " " & orders(1)
                                    Exit For
                                Next
                            Else
                                If order.Trim.Contains("[") Then order = "[" & order.Trim & "]"
                                If orderedby = "" Then orderedby = order Else orderedby &= order
                            End If
                        Next
                    Else
                        If OrderBy(o).Trim.Contains(" ") Then
                            Dim orders() As String = OrderBy(o).Trim.Split(" ")
                            For d As Integer = 0 To orders.Length - 1
                                If orders(0).Trim = "" Then Continue For
                                If Not orders(0).Trim.Contains("[") Then orders(0) = "[" & orders(0).Trim & "] " & orders(1).Trim
                                If orderedby = "" Then orderedby = orders(0).Trim Else orderedby &= ", " & orders(0).Trim
                                Exit For
                            Next
                        Else
                            If Not OrderBy(o).Trim.Contains("[") Then OrderBy(0) = "[" & OrderBy(o).Trim & "] "
                            If orderedby = "" Then orderedby = OrderBy(o).Trim Else orderedby &= ", " & OrderBy(o).Trim
                        End If
                    End If

                Next

            End If

            If orderedby <> "" Then mySQL &= " ORDER BY " & orderedby


        Catch ex As Exception
            MessageBox.Show("GetDataTable failed To compose the required statement" & vbLf & myTab,
                            "GetDataTable", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Return dt
        End Try

        Dim cmd As Object = Nothing
        Dim dr As Object = Nothing
        Dim odr As Object = Nothing

        Try

            'select the database type here...
            If ConString = "" Then ConString = GetConString()

            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
            cmd = New OleDbCommand(mySQL, NewCon)

            dt.Load(cmd.ExecuteReader())
            If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Catch ex As Exception

            'close depending on the database type
            Call ShowErrorForm(Nothing, "GetDataTable: " & myTab & " " & vbLf & ex.Message)

        Finally

            If Not dr Is Nothing Then dr = Nothing
            If Not cmd Is Nothing Then cmd.Dispose()
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return dt

    End Function
    Private Sub ExportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExportButton.Click


        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
            Dim rptTitle As String
            Dim rptJournNo As String
            If Me.PayeeIDComboBox.SelectedIndex = 0 Then 'MemberID
                rptCsSupplierID = 0
            Else
                rptCsSupplierID = GetCurrentPayeeID()
            End If

            Call SaveSettings()

            If SaveSet = True Then 'Save settings is True i.e OK

                MainMDI.StatusLabel.Text = "Exporting ..."
                Me.Cursor = Cursors.WaitCursor

                Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
                Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
                Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
                Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
                Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
                Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
                Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
                Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
                Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
                Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
                Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
                Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
                Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
                Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
                Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
                Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)

                _jTransTypeRpt = _jTransType

                Select Case _jTransType

                    Case 1 'Invoice Customer

                        rptTitle = "Customer Invoice"
                        rptJournNo = "Invoice No:"

                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value

                        If MySelectID <> 1 Then Call GetTaxStatus(MySelectID) Else TaxStatus = False
                        TaxStatus = True 'Done for the reports

                        If TaxStatus = True Then
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            ' cryRpt.SetParameterValue("CompanyID", MyCompanyID)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Invoice.pdf")

                        Else
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            ' cryRpt.SetParameterValue("CompanyID", MyCompanyID)

                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Invoice.pdf")
                        End If

                    Case 13
                        rptTitle = "Employee Items Issuance"
                        rptJournNo = "Issuance No:"

                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                        'Instantiate the Report
                        Dim cryRpt As New crItemIssuance
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)
                        ' cryRpt.SetParameterValue("CompanyID", MyCompanyID)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\EmployeeIssuance.pdf")

                    Case 2 'Issue PO

                        rptTitle = "Purchase Order"
                        rptJournNo = "PO No:"

                        'Instantiate the Report
                        Dim cryRpt As New crSupplierItemReceipt
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Purchase Order.pdf")


                    Case 3 'Make Payment

                        Dim frm As New MainMDI
                        frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                        Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & rptMyID).Length

                        If MyCount > 0 Then

                            'Instantiate the Report
                            Dim cryRpt As New crSupplierPayment
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("SupplierID", rptCsSupplierID)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Payment Receipt.pdf")

                        Else

                            'Instantiate the Report
                            Dim cryRpt As New crSupplierPayment
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("SupplierID", rptCsSupplierID)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Supplier Payments.pdf")


                        End If

                    Case 4 'Receive Bill
                    Case 5 'Recieve Payment

                        Dim frm As New MainMDI
                        frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                        Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & MyID).Length
                        rptCsSupplierID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                        If isThermal Then

                            'Instantiate the Report
                            Dim cryRpt As New crCustomerPaymentPOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            '  rptMyID = 0
                            '  cryRpt.SetParameterValue("CustomerID", rptCsSupplierID)
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("CompanyID", 1)

                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Payment Receipt.pdf")

                        Else

                            'Instantiate the Report
                            ' Dim cryRpt As New crCustomerAdvancePymt
                            Dim cryRpt As New crCustomerPayment
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            '   cryRpt.SetParameterValue("JournalID", rptCsSupplierID)
                            '  cryRpt.SetParameterValue("CustomerID", rptCsSupplierID)
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("CompanyID", 1)

                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Payment Receipt.pdf")

                        End If

                    Case 6 'Receive Items

                        rptTitle = "Item Receipt"
                        rptJournNo = "Ref No:"

                        'Instantiate the Report
                        Dim cryRpt As New crSupplierItemReceipt
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Item Receipt.pdf")


                    Case 7 'Receive Sales Order

                        rptTitle = "Customer Sales Order"
                        rptJournNo = "Ref No:"

                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value

                        If MySelectID <> 1 Then Call GetTaxStatus(MySelectID) Else TaxStatus = False
                        TaxStatus = True 'Done for the reports

                        If isThermal = True Then
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Sales Order.pdf")
                        Else
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoice
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Sales Order.pdf")
                        End If


                    Case 8 'Cash Sales

                        rptTitle = "Tithes & Offerings Receipt"
                        rptJournNo = "Receipt No:"
                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                        If MySelectID <> 1 Then Call GetTaxStatus(MySelectID) Else TaxStatus = False
                        TaxStatus = True 'Done for the reports
                        If TaxStatus = True Then
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Tithers.pdf")
                        Else
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Tithes.pdf")
                        End If



                    Case 9 'Bank Deposit


                    Case 10 'Bank Transfer


                    Case 11 'Issue Credit Memo

                        rptTitle = "Credit Memo"
                        rptJournNo = "Credit No:"
                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                        If MySelectID <> 1 Then Call GetTaxStatus(MySelectID) Else TaxStatus = False
                        TaxStatus = True 'Done for the reports


                        If isThermal = True Then
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Credit Memo.pdf")
                        Else
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoice
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Credit Memo.pdf")
                        End If

                    Case 33

                        rptTitle = "Employee Item Returns"
                        rptJournNo = "Returns No:"
                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                        'Instantiate the Report
                        Dim cryRpt As New crItemIssuance
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Item Returns.pdf")
                    Case 12 'Debit Memo

                        rptTitle = "Debit Memo"
                        rptJournNo = "Debit No:"

                        'Instantiate the Report
                        Dim cryRpt As New crSupplierItemReceipt
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.SetParameterValue("rptTitle", rptTitle)
                        cryRpt.SetParameterValue("JournalNo", rptJournNo)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Debit Memo.pdf")

                    Case 13 'Stock Issuance


                    Case 14 'Cash Purchase

                        'Instantiate the Report
                        Dim cryRpt As New crCashPurchaseReceipt
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Purchase Order.pdf")


                    Case 15 'Direct Debit


                    Case 16 'Capitalisation


                    Case 17 'Amortisation


                    Case 18 'Bank Charges


                    Case 19 'Bank Interest


                    Case 20 'Issue Quotation

                        rptTitle = "Customer Quotation"
                        rptJournNo = "Ref No:"

                        MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
                        If MySelectID <> 1 Then Call GetTaxStatus(MySelectID) Else TaxStatus = False
                        TaxStatus = True 'Done for the reports

                        If isThermal = False Then
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoice
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(Me.MyDataSet)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Quotation.pdf")
                        Else
                            'Instantiate the Report
                            Dim cryRpt As New crCustomerInvoicePOS
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(Me.MyDataSet)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.SetParameterValue("rptTitle", rptTitle)
                            cryRpt.SetParameterValue("JournalNo", rptJournNo)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Quotation.pdf")
                        End If


                    Case 21 'Write Cheque

                    Case 22

                        'Instantiate the Report
                        Dim cryRpt As New crCustomerRefund
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Refund.pdf")


                    Case 23

                        'Instantiate the Report
                        Dim cryRpt As New crSupplierRefund
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)
                        'Assign Parameters
                        cryRpt.SetParameterValue("JournalID", MyID)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Refund.pdf")

                    Case 29

                        rptMyID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
                        rptJournNo = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalNo.DisplayIndex).Value

                        'Instantiate the Report
                        'Dim cryRpt As New crPurchaseInquiry
                        ''Set the Report Document Datasource 
                        'cryRpt.SetDataSource(Me.MyDataSet)
                        ''Assign Parameters                                                                                                                                                                                                                                                                                                                 
                        'cryRpt.SetParameterValue("JournalID", MyID)
                        'cryRpt.SetParameterValue("JournalNo", rptJournNo)
                        'cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\PurchaseInquiry.pdf")


                End Select

                'Call FillUsers()
                Call Naming()
                MainMDI.StatusLabel.Text = "Export Successful"
                Me.Cursor = Cursors.Default



            End If

        End If

    End Sub

    Private Sub PrintSetting()

        Me.PrintDialog1.Reset()
        Me.PrintDialog1.Dispose()
        Me.PrintDocument1.Dispose()

        'Reset Variables
        nCopy = 1
        sPage = 1
        ePage = 3
        PrinterName = ""
        PrintSet = False

        'Open the PrintDialog 
        Me.PrintDialog1.Document = Me.PrintDocument1
        Dim dr As DialogResult = Me.PrintDialog1.ShowDialog()

        If dr = Windows.Forms.DialogResult.OK Then

            'Get the Copy times 
            nCopy = Me.PrintDocument1.PrinterSettings.Copies
            'Get the number of Start Page 
            sPage = Me.PrintDocument1.PrinterSettings.FromPage
            'Get the number of End Page 
            ePage = Me.PrintDocument1.PrinterSettings.ToPage
            'Get the printer name 
            PrinterName = Me.PrintDocument1.PrinterSettings.PrinterName


            PrintSet = True 'The user sets the printdialog

        Else
            PrintSet = False 'The user cancelled the printdialog
        End If

    End Sub

    Private Sub SaveSettings()

        Dim dialog As New FolderBrowserDialog

        dialog.Description = "Select or create a new destination folder where the files will be exported to:"
        dialog.RootFolder = Environment.SpecialFolder.Desktop

        Dim result As DialogResult = dialog.ShowDialog()

        If result = Windows.Forms.DialogResult.OK Then

            destinationPath = dialog.SelectedPath
            SaveSet = True

        Else
            SaveSet = False
            Dim result2 As DialogResult = MessageBox.Show("You did not select a destination folder for exporting the files," & vbCr & _
            "Your files will not be exported" & vbCr & vbCr & _
            "Would you like to select Export destination?", "No Export Destination", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
            If result2 = Windows.Forms.DialogResult.OK Then
                dialog.ShowDialog()
            Else
                Exit Sub
            End If
        End If

    End Sub

    Private Sub ReverseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReverseButton.Click

        Dim Count As Integer = Me.JournalDataGridView.RowCount
        If Count = 0 Then
            Call NoRecordMessage()
        Else


            Dim result As DialogResult = MessageBox.Show("Are sure you want to reverse this payment?," & vbCr & _
               "You cannot undo once reversed!", _
               "Reverse Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Information)

            If result = Windows.Forms.DialogResult.Yes Then

                Dim TotalAmt As Double = 0.0
                Dim BankAcID As Integer = 0
                Dim ARAPID As Integer = 0
                Dim JID As Integer = 0
                Dim JournalNo As String = ""

                Dim CreditsBF As Double = 0.0
                Dim Credits As Double = 0.0
                Dim CurrOverPayment As Double = 0.0

                Dim CreditsBFToRvrs As Double = 0.0
                Dim CreditsToRvrs As Double = 0.0

                Dim ConvertedJID As Integer = 0
                Dim TaxlesAmt As Double = 0.0


                Dim namID As Integer = 0

                JID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
                BankAcID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridActDepositedTo.DisplayIndex).Value
                ARAPID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridAccountID.DisplayIndex).Value
                TotalAmt = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridTotalAmt.DisplayIndex).Value
                JournalNo = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalNo.DisplayIndex).Value
                namID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridNameID.DisplayIndex).Value
                jCurr = 1
                jExchRate = 1 'Changed to the bank rate

                jpymthID = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridPymtMethodID.DisplayIndex).Value
                jchqNo = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridChequeNo.DisplayIndex).Value
                jclsID = 2
                jdepToID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridActDepositedTo.DisplayIndex).Value
                jaddress = Me.JournalDataGridView.CurrentRow.Cells(Me.JournalDataGridAddress.DisplayIndex).Value


                'Find the rate/BankCurrency at which the money was put in the bank

                Dim NewCon As New OleDbConnection(GetConString)
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()
                Dim dr9 As OleDbDataReader = Nothing

                Dim myRows9 As New OleDbCommand
                Dim Query9 As String = ""

                Query9 = "SELECT [CurrencyID], ExchangeRate FROM ActPosting WHERE JournalID = " & JID & " And AccountID = " & jdepToID

                myRows9.CommandText = Query9
                myRows9.Connection = NewCon
                dr9 = myRows9.ExecuteReader()

                'Get the Pending Commissions and Remit Dues
                Do While dr9.Read()
                    If Not dr9("CurrencyID") Is DBNull.Value Then jCurrBank = dr9("CurrencyID")
                    If Not dr9("ExchangeRate") Is DBNull.Value Then jBankExRate = dr9("ExchangeRate")
                    Exit Do
                Loop

                myRows9.Dispose()
                If Not dr9 Is Nothing Then If Not dr9.IsClosed Then dr9.Close()

                If jBankExRate <> 1.0 Then isForeign = False Else isForeign = False

                CreditsBF = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridCreditsBF.DisplayIndex).Value
                Credits = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridCredits.DisplayIndex).Value

                If con.State = ConnectionState.Closed Then con.Open() 'Open connection

                Dim OverPayStr As String = ""
                If _TransTypej = 5 Then
                    OverPayStr = "SELECT * FROM CustomerOverPayment WHERE CustomerID = " & namID
                ElseIf _TransTypej = 3 Then
                    OverPayStr = "SELECT * FROM SupplierOverPayment WHERE SupplierID = " & namID
                End If

                Dim drOverPay As OleDbDataReader
                Dim RowsOverPay As New OleDbCommand
                RowsOverPay.CommandText = OverPayStr
                RowsOverPay.Connection = con
                drOverPay = RowsOverPay.ExecuteReader()

                Do While drOverPay.Read()
                    If Not drOverPay("Amount") Is DBNull.Value Then CurrOverPayment = drOverPay("Amount")
                    Exit Do
                Loop

                If Credits > 0 And CurrOverPayment > 0 Then
                    If CurrOverPayment >= Credits Then
                        CreditsToRvrs = Credits
                    Else
                        CreditsToRvrs = CurrOverPayment
                    End If
                End If

                Credits = CreditsToRvrs


                Dim dr As OleDbDataReader
                Dim Rows As New OleDbCommand("SELECT * FROM PaymentDetails WHERE JournalID = " & JID, con)
                dr = Rows.ExecuteReader()


                Do While dr.Read()

                    'Get the Values
                    Dim InvBillID As Integer = 0
                    Dim AmtPaid As Double = 0.0

                    If Not dr("AmtPaid") Is DBNull.Value Then AmtPaid = dr("AmtPaid")
                    If Not dr("InvBillID") Is DBNull.Value Then InvBillID = dr("InvBillID")

                    'Revert the Invoice Changes (Reverse)
                    Dim dr1 As OleDbDataReader
                    Dim Rows1 As New OleDbCommand("SELECT AmtDue, TotalAmt, ConvertedJID FROM Journal WHERE JournalID = " & InvBillID, con)
                    dr1 = Rows1.ExecuteReader()

                    Do While dr1.Read()

                        'Find if this converted Bill had a tax on it then post the tax (CONVERTEDID)
                        'Get from the ACTPOSTING what the converted Id is
                        'if it has tax then post the tax

                        Dim AmtDue As Double = 0.0
                        Dim OriginalAmt As Double = 0.0
                        Dim NewAmtDue As Double = 0.0
                        Dim Refundable As Boolean = False
                        Dim TaxAmt As Double = 0.0
                        Dim TaxID As Integer = 0.0


                        If Not dr1("TotalAmt") Is DBNull.Value Then OriginalAmt = dr1("TotalAmt")
                        If Not dr1("AmtDue") Is DBNull.Value Then AmtDue = dr1("AmtDue")
                        If Not dr1("ConvertedJID") Is DBNull.Value Then ConvertedJID = dr1("ConvertedJID")



                        NewAmtDue = AmtDue + AmtPaid
                        If NewAmtDue < OriginalAmt Then
                            Refundable = True
                        End If

                        Dim Rows2 As New OleDbCommand("UPDATE Journal SET AmtDue = " & NewAmtDue &
                                                      ", Paid = False" &
                                                      ", Refundable = " & Refundable &
                                                      " WHERE JournalID = " & InvBillID, con)
                        Rows2.ExecuteNonQuery()


                        Exit Do
                    Loop

                    If Not dr1 Is Nothing Then If Not dr1.IsClosed Then dr1.Close()

                Loop

                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                Dim PymtRows As New OleDbCommand("UPDATE Journal SET isReversed = True" &
                                                     " WHERE JournalID = " & JID, con)
                PymtRows.ExecuteNonQuery()

                If con.State = ConnectionState.Open Then con.Close()


                ' newFile = InputBox("Type Your Memo Here...", "Memo")

                'Dim frm As New AddMemo
                'frm.ShowDialog()
                'newFile = frm.MemoTextBox.Text
                'frm.Close()

                If newFile <> "" Then
                    jmemo = newFile

                Else
                    MainMDI.StatusLabel.Text = "No Name supplied!"
                End If

                'Create a Reverse of the Payment
                If _TransTypej = 5 Then

                    jamt = TotalAmt
                    jtAmt = jamt
                    jtblID = 1 'Donors
                    jactID = ARAPID
                    jjNo = "RP "
                    jttpID = 5 'Payment
                    jnameID = namID
                    jcustID = namID
                    jdesc = "Payment Reverse for (" & JournalNo & ")"
                    ' jdesc = jmemo
                    jcusMsg = jdesc
                    jquan = 1
                    jrate = jamt
                    jamtdue = 0
                    jpaid = False
                    jrefund = False
                    jmemo = newFile
                    jclsID = 2

                    Dim myGuid As String = UCase(Guid.NewGuid().ToString())


                    Call SaveJournal(jisNew, 0, jdtd, jjNo, jPONo, jchqNo, jttpID, jactID, jundepGp, jdepTo, jdepToID, 2, jtAmt, jsuppID, jcustID, jtenID, jlldID, jamtpd, jbal, jamtdue, Credits, CreditsBF, jpymt, jnameID, jtblID, jtblName, jclsID, jpymthID, jaddress, jmemo, jcusMsg, jbillRcd, jbilled, jcredit, jincVAT, jtoPrint, junDep, jdelvd, jpaid, jvoid, jrefund, jrefunded, jreconciled, jopening, jposted, jactive, jFYclose, jConvJID, jConv, jExchRate, jCurr)


                    If con.State = ConnectionState.Open Then con.Close()
                    jmyJID = GetMyTableNewID("JournalID", "Journal")
                    If con.State = ConnectionState.Open Then con.Close()


                    jjNo = TransactionSerialGen(jmyJID, jttpID)
                    jjBSID = 0
                    jjPLID = 0


                    'Dr. Account Receivable
                    Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, (jtAmt - Credits), jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                    If CreditsToRvrs > 0 Then

                        'Dr. Account Receivable (Advance)
                        jactID = 45
                        jdesc = "Advance Receipt Reverse for (" & JournalNo & ")"
                        Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, CreditsToRvrs, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                        ''Dr Bank
                        'jactID = BankAcID 'Cash and Bank
                        'Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, CreditsToRvrs, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                        Dim RowsAdvance As New OleDbCommand("UPDATE CustomerOverPayment SET Amount = " & (CurrOverPayment - CreditsToRvrs) &
                                                    " WHERE CustomerID = " & namID, con)
                        RowsAdvance.ExecuteNonQuery()

                    End If

                    'Dr Bank
                    If BankAcID > 0 Then jactID = BankAcID Else jactID = 4 'Cash and Bank
                    Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jBankExRate, jCurrBank)


                    If CreditsBF > 0 Then

                        'Cr. Account Receivable (Advance)
                        jactID = 45
                        jdesc = "Applied Credits Reverse for (" & JournalNo & ")"
                        Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, CreditsBF, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                        'Dr. Account Receivable (Customer)
                        jactID = ARAPID
                        Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, CreditsBF, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                        Dim RowsAppplied As New OleDbCommand("UPDATE CustomerOverPayment SET Amount = " & (CurrOverPayment + CreditsBF) &
                                                    " WHERE CustomerID = " & namID, con)
                        RowsAppplied.ExecuteNonQuery()

                    End If

                ElseIf _TransTypej = 3 Then

                    jamt = TotalAmt
                    jtAmt = jamt
                    jtblID = 2
                    jtblName = "Suppliers"
                    jactID = ARAPID
                    jjNo = "MP "
                    jttpID = 3 'Payment
                    jnameID = namID
                    jsuppID = namID
                    jmemo = "Make Payment Reverse for (" & JournalNo & ")"
                    jdesc = jmemo
                    jcusMsg = jmemo
                    jquan = 1
                    jrate = jamt
                    jamtdue = 0
                    jpaid = False
                    jrefund = False
                    jExchRate = jExchRate
                    curr = jCurr

                    Dim myGuid As String = UCase(Guid.NewGuid().ToString())

                    '   Call SaveJournal(jisNew, 0, jdtd, jjNo, jPONo, jchqNo, jttpID, jactID, jundepGp, jdepTo, jdepToID, 1, jtAmt, jsuppID, jcustID, jtenID, jlldID, 0, jamtpd, jbal, jamtdue, Credits, CreditsBF, jpymt, jnameID, jtblID, jtblName, jclsID, jpymthID, jaddress, jmemo, jcusMsg, jbillRcd, jbilled, jcredit, jincVAT, jtoPrint, junDep, jdelvd, jpaid, jvoid, jrefund, jrefunded, jreconciled, jopening, jposted, jactive, jFYclose, jConvJID, jConv, jExchRate, jCurr, jdtd)



                    If con.State = ConnectionState.Open Then con.Close()
                    jmyJID = GetMyTableNewID("JournalID", "Journal")
                    If con.State = ConnectionState.Open Then con.Close()

                    jjNo = TransactionSerialGen(jmyJID, jttpID)
                    jjBSID = 0
                    jjPLID = 0

                    'Go to JPOURNALPL  TABLE AND FIND IF THIS PO HAD TAX ATTACHED TO IT ACCOUNTID = 1 TAXID = 2
                    'Count if there is a Bs/PL side with TaxID
                    Dim BSQuery As String = ""
                    Dim PLQuery As String = ""
                    Dim bsCount As Integer = 0
                    Dim plCount As Integer = 0
                    Dim BSTAxAmt As Double = 0.0
                    Dim PlTaxAmt As Double = 0.0
                    Dim BsTaxTot As Double = 0.0
                    Dim PLTaxTot As Double = 0.0

                    BSQuery = "SELECT Count(*) AS RowCount FROM JournalBS WHERE TaxID > 1 And TaxAmt > 0 And JournalID = " & ConvertedJID
                    bsCount = RecordCount(BSQuery, "RowCount")

                    PLQuery = "SELECT Count(*) AS RowCount FROM JournalPL WHERE TaxID > 1 And TaxAmt > 0 And JournalID = " & ConvertedJID
                    plCount = RecordCount(PLQuery, "RowCount")

                    If plCount > 0 Or bsCount > 0 Then 'Whwre there was Taxation

                        'Get the Total Taxes from BS aand PL
                        If bsCount > 0 Then
                            Dim dr3 As OleDbDataReader
                            Dim Rows3 As New OleDbCommand("SELECT Amount, TaxID, TaxAmt FROM JournalBS WHERE JournalID = " & ConvertedJID, con)
                            dr3 = Rows3.ExecuteReader()
                            Do While dr3.Read
                                ' If Not dr3("Amount") Is DBNull.Value Then TaxlesAmt = dr3("Amount")
                                If Not dr3("TaxAmt") Is DBNull.Value Then BsTaxTot += dr3("TaxAmt")
                                ' If Not dr3("TaxID") Is DBNull.Value Then jtaxID = dr3("TaxID")
                            Loop

                        End If

                        'PLTAxes
                        If plCount > 0 Then
                            Dim dr4 As OleDbDataReader
                            Dim Rows4 As New OleDbCommand("SELECT Amount, TaxID, TaxAmt FROM JournalPL WHERE JournalID = " & ConvertedJID, con)
                            dr4 = Rows4.ExecuteReader()
                            Do While dr4.Read
                                '  If Not dr4("Amount") Is DBNull.Value Then TaxlesAmt = dr4("Amount")
                                If Not dr4("TaxAmt") Is DBNull.Value Then PLTaxTot += dr4("TaxAmt")
                                '   If Not dr4("TaxID") Is DBNull.Value Then jtaxID = dr4("TaxID")
                            Loop

                        End If
                        'Cr Account Payable with total amount

                        jtaxAmt = PLTaxTot + BsTaxTot 'Total Taxes


                        'Check if there was TaxID
                        If jtaxAmt > 0 Then
                            jtAmt = jtAmt - jtaxAmt
                        Else
                            jtAmt = jtAmt
                        End If

                        Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                        'Dr Bank with everything
                        jtAmt = jtAmt + jtaxAmt
                        If BankAcID > 0 Then jactID = BankAcID Else jactID = 4 'Cash and Bank
                        Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jBankExRate, jCurrBank)


                        If jtaxAmt > 0.0 Then  'Post tax

                            Dim DrCrID As Integer = 1
                            jactID = 1 'the TaxControl Account
                            If jtblID = 1 Or jtblID = 3 Or jtblID = 4 Then '1; Customer, 3; Tenant
                                jdesc = "Memo for tax Reversal: output tax on : " & jtAmt
                            ElseIf jtblID = 2 Then
                                jdesc = "Memo for tax Reversal: Input tax on : " & jtAmt
                            Else
                                jdesc = "Memo for Tax on Reversal: " & jtAmt
                            End If

                            Select Case jttpID
                                Case 12
                                    DrCrID = 1 'Debit Expense
                                Case Else
                                    DrCrID = 2 'Credit Expense
                            End Select

                            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, DrCrID, jtaxAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jBankExRate, jCurrBank)


                            If con.State = ConnectionState.Open Then con.Close()
                            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)

                            Call Naming()

                            Call DgridColor()

                            Exit Sub

                        End If

                    Else 'No Taxations were involved

                        'Normal Postings
                        'Dr. Account Receivable
                        Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                        'Dr Bank
                        If BankAcID > 0 Then jactID = BankAcID Else jactID = 4 'Cash and Bank
                        Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jBankExRate, jCurrBank)


                    End If


                End If


                'POST THE TAX HERE
                'FIND IF THERE WAS TAXID IN THIS BILL/INVOICE

                If con.State = ConnectionState.Open Then con.Close()
                Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)


            End If

            Call Naming()
            Call DgridColor()
        End If

    End Sub

    Private Function GetMyTablePK_GUID(ByVal GUIDField As String, ByVal MyGUID As String, ByVal MyPK As String, ByVal MyTable As String)

        Dim myNewID As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim myRows As New OleDbCommand
        Dim dr As OleDbDataReader
        Dim myStr As String = "SELECT " & MyPK & " AS NewID FROM " & MyTable & " WHERE " & GUIDField & " LIKE '" & MyGUID & "'"
        myRows.CommandText = myStr
        myRows.Connection = con
        dr = myRows.ExecuteReader()

        Do While dr.Read
            myNewID = dr("NewID")
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myNewID

    End Function

    Private Function GetMyTableNewID(ByVal MyPK As String, ByVal MyTable As String)

        Dim myNewID As Integer = 0

        'If con.State = ConnectionState.Closed Then con.Open()
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim myRows As New OleDbCommand
        Dim dr As OleDbDataReader
        Dim myStr As String = "SELECT MAX(" & MyPK & ") AS NewID FROM " & MyTable
        myRows.CommandText = myStr
        myRows.Connection = NewCon
        dr = myRows.ExecuteReader()

        Do While dr.Read
            myNewID = dr("NewID")
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myNewID

    End Function

    Private Sub DgridColor()

        If _TransTypej = 3 Or _TransTypej = 5 Then

            Dim i As Integer = 0
            Dim rws As Integer = Me.JournalDataGridView.RowCount
            Do While i < rws
                If Me.JournalDataGridView(Me.dgridisReverse.DisplayIndex, i).Value Then
                    Me.JournalDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.AliceBlue
                End If
                i += 1
            Loop

        End If

    End Sub

    Dim SrchStr As String = ""

    Private Sub TransactionTypeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TransactionTypeComboBox.SelectedIndexChanged

        Me.NotesReportsButton.Visible = False

        If Not FrmShown Then Exit Sub

        If Me.TransactionTypeComboBox.SelectedIndex > -1 And Me.TransactionTypeComboBox.SelectedIndex <= Titlecount Then

            Dim myUserID As Integer = 0
            Dim myTransType As String = ""
            Dim TransTypeID As Integer = 0

            Me.SearchCriteriaComboBox.Enabled = True
            Me.NameTextBox.Enabled = True
            Me.SearchGroupBox.Enabled = True

            If Me.UsersComboBox.SelectedIndex = -1 Then
                myUserID = 0
            ElseIf Me.UsersComboBox.SelectedIndex > 0 Then
                myUserID = Me.GetCurrentUserID()

            ElseIf Me.UsersComboBox.SelectedIndex = 0 Then
                myUserID = 0
            End If

            If Me.TransactionTypeComboBox.SelectedIndex = 0 Then
                TransTypeID = 0
            Else
                TransTypeID = Me.GetCurrentTransactionTypeID
            End If


            Me.ConvertButton.Visible = False

            dJID = Me.dgridJournalID.DisplayIndex
            dActID = Me.dgridAccountID.DisplayIndex
            dClassID = Me.JournalDataGridClassID.DisplayIndex
            dSuppilerID = Me.dgvsProviderID.DisplayIndex
            dCustomerID = Me.JournalDataGridCustomerID.DisplayIndex
            dDepositToID = Me.dgridActDepositedTo.DisplayIndex
            dPymtMtdID = Me.JournalDataGridPymtMethodID.DisplayIndex
            dPostedID = Me.JournalDataGridPosted.DisplayIndex
            dNameID = Me.dgridNameID.DisplayIndex

            'Added
            dApproved = Me.dgvApproved.DisplayIndex


            dTransTypeID = Me.dgvTransTypeID.DisplayIndex

            ClientID = Me.JournalDataGridTableID.DisplayIndex

            'Reset the Search
            Me.SearchCriteriaComboBox.SelectedIndex = -1
            Me.NameTextBox.Text = ""
            Me.SearchCriteriaComboBox.Text = "-Search-"
            Me.SearchDateTimePicker.Visible = False
            Me.NameTextBox.Visible = True
            Me.JournalBindingSource.Sort = "Dated DESC, JournalID DESC"
            Me.dgvBillNo.Visible = False
            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

            Me.JournalDataGridCustomerID.Visible = False

            Me.dgvsProviderID.Visible = False
            Me.dgvisSent.Visible = False

            If TransTypeID > 0 Then

                Select Case TransTypeID

                    Case 0 'AllTransactions

                    Case 1 'Invoice

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "   Delivery Note"
                        Dim CurTitleNam As String = ""
                        If CoProductID = 2 Then
                            MainMDI.StatusLabel.Text = "Donor Obligations ... "
                            CurTitleNam = " Donor Obligations"
                            _TableID = 4 'Customer
                            Journ = "Donor Obligations"
                            JournNoGen = "Obl"
                            Me.dgridTotalAmt.HeaderText = "Amount Obligated"


                        Else
                            MainMDI.StatusLabel.Text = "Member Pledges... "
                            CurTitleNam = " Member Pledges"
                            _TableID = 1 'Customer
                            Journ = "Member Pledges"
                            JournNoGen = "Inv"
                            Me.dgridTotalAmt.HeaderText = "Amount Pledged"


                        End If
                        'Assign Values
                        _TransType = 1 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.JournalDataGridTableID.Visible = False


                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = True

                        Me.PrintButton.Visible = True

                        Me.CloneButton.Visible = False
                        Me.EditButton.Visible = False

                        Call Filter()

                        Me.JournalBindingSource.Filter = mySrchStr & " And " & "Active = 1 And TableID IN(1, 4) And CompanyID = " & MyCompanyID

                        If CoProductID = 2 Then
                            Me.Text = " Donor Obligations"
                            Me.dgridJournalNo.HeaderText = "Obligations No"
                        Else
                            Me.Text = " Member Pledges"
                            Me.dgridJournalNo.HeaderText = "Pledge No"

                        End If

                        Call Naming()
                        'Call FillUsers()

                        Call CalculateTotals()
                        '  Call LoadPayeeList(TransTypeID)

                        Me.SplitContainer1.Panel2Collapsed = False

                        Me.JournalDataGridCustomerID.Visible = True


                    Case 13

                        Me.NotesReportsButton.Visible = False
                        Me.NotesReportsButton.Text = "   Delivery Note"
                        Dim CurTitleNam As String = ""

                        MainMDI.StatusLabel.Text = "Employee Items Issuances... "
                        CurTitleNam = "  Employee Items Issuances... "
                        _TableID = 8 'Customer
                        Journ = "Employee Items Issuances... "
                        JournNoGen = "SII"
                        Me.dgridTotalAmt.HeaderText = "Amount Value"


                        'Assign Values
                        _TransType = 13 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.JournalDataGridTableID.Visible = False


                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False

                        Me.PrintButton.Visible = True

                        Me.CloneButton.Visible = False
                        Me.EditButton.Visible = False
                        Call Filter()

                        Me.JournalBindingSource.Filter = mySrchStr & " And " & "Active = 1 And TableID =  8"
                        Me.Text = " Employee Item Issuances"
                        Me.dgridJournalNo.HeaderText = "Issuance No"


                        Call Naming()

                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.EditButton.Visible = True
                    Case 2 'Purchase Order

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "Goods Received Note"

                        MainMDI.StatusLabel.Text = "Purchase Orders ... "

                        Dim CurTitleNam As String = " Purchase Orders"
                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 2 'PO
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Purchase Order"
                        JournNoGen = "PO "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.NotesReportsButton.Visible = True
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        Me.Text = " Purchase Orders"
                        Me.dgridJournalNo.HeaderText = "PO No"




                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Call Naming()
                        'Call FillUsers()
                        Call CalculateTotals()
                        ' 'Call FillTransactionName()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.JournalDataGridCustomerID.Visible = False


                    Case 3, 30 'Pay Bill

                        MainMDI.StatusLabel.Text = "Payments made ... "

                        Dim CurTitleNam As String = " Payments made"

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 3 'Pay Bill
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Pay Bill "
                        JournNoGen = "PB "


                        Select Case CoProductID

                            Case 1
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                            Case 2
                                If LoginGroupID = 5 Then Me.ReverseButton.Visible = True
                            Case 3
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                        End Select

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 3 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 3 And TableID = 2 And CompanyID = " & MyCompanyID
                        'End If

                        Me.SplitContainer1.Panel2Collapsed = False

                        Me.EditButton.Visible = False
                        Me.CloneButton.Visible = False
                        Me.Text = " Payments made"
                        Me.dgridJournalNo.HeaderText = "Ref. No"

                        Me.dgridTotalAmt.HeaderText = "Amount Received"
                        Me.JournalDataGridTableID.Visible = False

                        Me.dgridisReversed.Visible = False
                        '.dgridisReverse.Visible = True



                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.JournalDataGridCustomerID.Visible = False

                        Me.dgvsProviderID.Visible = True
                        Me.JournalDataGridPymtMethodID.Visible = True

                    Case 4 'Bill

                        MainMDI.StatusLabel.Text = "Bills ... "

                        Dim CurTitleNam As String = " Bills"
                        Me.SplitContainer1.Panel2Collapsed = False

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 4 'Bill
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Bill "
                        JournNoGen = "Bill "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then

                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 4 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 4 And TableID = 2 And CompanyID = " & MyCompanyID

                        '  End If
                        Me.Text = " Bills"
                        Me.dgridJournalNo.HeaderText = "Bill No"
                        Me.EditButton.Text = "Details"
                        Me.CloneButton.Visible = False



                        Me.ExportButton.Visible = False
                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 5 'Receive Payment

                        MainMDI.StatusLabel.Text = "Payments Received ... "

                        Dim CurTitleNam As String = " Payments Received"

                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 5 'Receive Payment
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Receive Payment"
                        JournNoGen = "RP "

                        ' If RoleID = 1 Then Me.ReverseButton.Visible = True
                        Select Case CoProductID
                            Case 1
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                            Case 2
                                If LoginGroupID = 5 Then Me.ReverseButton.Visible = True Else Me.ReverseButton.Visible = False
                            Case 3
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                        End Select


                        If CoProductID = 2 Then Me._jTableID = 4 Else Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        'Test Code

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 5 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 5 And TableID = 1 And CompanyID = " & MyCompanyID
                        'End If


                        Me.EditButton.Visible = False
                        Me.CloneButton.Visible = False

                        Me.Text = " Payments Received"
                        Me.dgridJournalNo.HeaderText = "Ref. No"
                        Me.dgridCredits.Visible = True
                        Me.dgridCreditsBF.Visible = True

                        Me.dgridTotalAmt.HeaderText = "Amount Received"
                        Me.JournalDataGridTableID.Visible = False

                        Me.dgridisReversed.Visible = True
                        '.dgridisReverse.Visible = True


                        '  
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        JournalDataGridPymtMethodID.Visible = True
                    Case 6 'Item Receiptcount

                        MainMDI.StatusLabel.Text = "Item Receipts ... "

                        Dim CurTitleNam As String = " Item Receipts"

                        'Assign Values
                        _TableID = 2
                        _TransType = 6 'Item Receipt
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Item Receipt "
                        JournNoGen = "Rcp "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen


                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 6 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 6 And TableID = 2 And CompanyID = " & MyCompanyID

                        '  End If
                        Me.Text = " Item Receipts"
                        Me.dgridJournalNo.HeaderText = "Receipt No"
                        Me.ViewButton.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 7 'SalesOrder


                        Me.ConvertButton.Visible = True

                        MainMDI.StatusLabel.Text = "Recieved Orders ... "

                        Dim CurTitleNam As String = " Credit Memos Issued"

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

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False




                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 7 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 7 And TableID = 1 And CompanyID = " & MyCompanyID

                        ' End If
                        Me.Text = " Recieved Orders"
                        Me.dgridJournalNo.HeaderText = "Order No"
                        Me.NotesReportsButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False


                    Case 8 'CashSales

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "   Delivery    Note"
                        Me.dgvBillNo.Visible = False
                        MainMDI.StatusLabel.Text = "Tithes and Offerings ... "
                        Me.dgvisSent.Visible = True

                        Dim CurTitleNam As String = " Tithes && Offerings"
                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 8 'Cash Sales
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Tithes && Offerings"
                        JournNoGen = "CS "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.ReverseButton.Visible = False
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = True
                        Me.PrintButton.Visible = True
                        Me.dgvisSent.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 8 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 8 And TableID = 1 And CompanyID = " & MyCompanyID

                        ' End If

                        Me.Text = " Tithes && Offerings"
                        Me.dgridJournalNo.HeaderText = "Receipt No"
                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.JournalDataGridCustomerID.Visible = True

                        JournalDataGridPymtMethodID.Visible = True
                    Case 9 'Bank Deposit

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 9 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 9 And CompanyID = " & MyCompanyID
                        'End If
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 10, 29, 27 'Bank Transfer

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 10 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 10 And CompanyID = " & MyCompanyID
                        'End If
                        _TableID = 0
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = True And CompanyID = " & MyCompanyID


                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 11 'Credit Memo

                        MainMDI.StatusLabel.Text = "Credit Memos ... "

                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 11 'Credit Memo
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Credit Memo"
                        JournNoGen = "CrM "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID
                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 11 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 11 And TableID = 1 And CompanyID = " & MyCompanyID

                        'End If
                        Me.Text = " Credit Memos Issued"
                        Me.dgridJournalNo.HeaderText = "Ref. No"


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                    Case 33
                        MainMDI.StatusLabel.Text = "Employee Items Returns..."

                        'Assign Values
                        _TableID = 8 'Customer
                        _TransType = 33 'Credit Memo
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Employee Items Returns"
                        JournNoGen = "EIR "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 8 And CompanyID = " & MyCompanyID
                        Me.Text = " Employee Items Returns"
                        Me.dgridJournalNo.HeaderText = "Return No"


                        Call Naming()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                    Case 12 'DebitMemo TableID2

                        MainMDI.StatusLabel.Text = "Debit Memo ... "

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 12 'Debit Memo
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Debit Memo"
                        JournNoGen = "DrM "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 12 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 12 And TableID = 2 And CompanyID = " & MyCompanyID
                        'End If

                        Me.Text = " Debit Memos Issued"
                        Me.dgridJournalNo.HeaderText = "Ref. No"



                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True

                        Call Naming()

                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()

                        Me.SplitContainer1.Panel2Collapsed = False



                    Case 14 'CashPurchases

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "Goods Received Note"

                        MainMDI.StatusLabel.Text = "Direct Expenses ... "

                        Dim CurTitleNam As String = " Direct Expenses"

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 14 'Cash Purchase
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Direct Expenses "
                        JournNoGen = "CP "


                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 14 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 14 And TableID = 2 And CompanyID = " & MyCompanyID

                        '  End If
                        Me.Text = " Direct Expenses"
                        Me.dgridJournalNo.HeaderText = "Ref. No"



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = True
                        Me.PrintButton.Visible = True

                        Me.dgvsProviderID.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 15 'Direct Debit

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 15 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 15 And CompanyID =" & MyCompanyID

                        'End If
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 16 'Capitalisation
                        _TableID = 0 'Supplier

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()

                    Case 17 'Amortisation

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        ' Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 17 And CompanyID = " & MyCompanyID
                        Call CalculateTotals()
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.PrintButton.Visible = False

                    Case 18 'Bank Charges

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 18 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 18 And CompanyID = " & MyCompanyID

                        ' End If
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 19 'Bank Interest

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 19 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 19 And CompanyID = " & MyCompanyID

                        ' End If
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 20 'Estimate

                        Me.ConvertButton.Visible = True

                        Dim CurTitleNam As String = " Quotations"

                        MainMDI.StatusLabel.Text = "Quotations ... "

                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 20 'Estimate
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Quotation"
                        JournNoGen = "Est "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen


                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True
                        Me.CloneButton.Enabled = False
                        'TODO: Filter the Records based on the user Privilege

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 20 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 20 And TableID = 1 And CompanyID = " & MyCompanyID

                        'End If
                        Me.Text = " Quotations"
                        Me.dgridJournalNo.HeaderText = "Ref. No"


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 21 'Write Cheque

                        MainMDI.StatusLabel.Text = "Cheques... "

                        Me.Text = "Cheques"

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 21 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 21 And CompanyID = " & MyCompanyID

                        'End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 22 'Make Refund

                        MainMDI.StatusLabel.Text = "Refunds ... "

                        Me.Text = "Make Refunds..."
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 22 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 22 And CompanyID = " & MyCompanyID

                        '   End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 23 'Receive Refund

                        MainMDI.StatusLabel.Text = "Recieve Refund..."
                        Me.Text = "Recieve Refunds"

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 23 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 23 And CompanyID =" & MyCompanyID

                        'End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 24 'Bank Interest Earned

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 24 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 24 And CompanyID = " & MyCompanyID
                        '   End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 25 'None Posting

                        Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 25 And CompanyID =" & MyCompanyID
                        Call CalculateTotals()
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False


                    Case 26 'Capital Reverse

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 26 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 26 And CompanyID = " & MyCompanyID
                        'End If
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 27 'ContraEntries

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID


                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 27 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 27 And CompanyID = " & MyCompanyID
                        'End If


                        'Assign Values
                        _TableID = 0 'Customer
                        _TransType = 27 'Contra
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Contra-Entry"
                        JournNoGen = "CEntry"

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 28 'BankingUndepositedFunds

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID


                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransType = 28 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 28 And CompanyID = " & MyCompanyID
                        ' End If
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                    Case 29 'Purchase Inquiry


                        Select Case CoProductID
                            Case 1
                                If RoleID = 1 Then Me.ConvertButton.Visible = True
                            Case 2
                                If LoginGroupID = 7 Then Me.ConvertButton.Visible = True 'Procure
                            Case 3
                                If RoleID = 1 Then Me.ConvertButton.Visible = True
                        End Select


                        MainMDI.StatusLabel.Text = "Purchase Inquiry ... "

                        Dim CurTitleNam As String = " Purchase Inquiry"
                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 29 'Purchase Inquiry
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Purchase Inquiry"
                        JournNoGen = "PI "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 29 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 29 And TableID = 2 And CompanyID = " & MyCompanyID
                        'End If

                        Me.Text = " Purchase Orders"
                        Me.dgridJournalNo.HeaderText = "PO No"





                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()

                        Me.SplitContainer1.Panel2Collapsed = False

                End Select

                Call Naming()
                'Call FillUsers()
                'Call FillTransactionName()
                Call CalculateTotals()
                Me.SplitContainer1.Panel2Collapsed = False

            ElseIf TransTypeID = 0 Then

                MainMDI.StatusLabel.Text = "All Transactions ... "

                Dim CurTitleNam As String = " All Transactions"
                Me.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

                Call Filter()
                Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID
                '   Me.JournalBindingSource.Filter = "Active = 1 And CompanyID = " & MyCompanyID

                Call Naming()
                ' 'Call FillUsers()
                'Call FillTransactionName()
                Call CalculateTotals()
                Call FillTransactionName()

                Me.Text = " All Transactions"
                Me.dgridJournalNo.HeaderText = "Transactions No"

                Me.dgridTotalAmt.HeaderText = "Total Amount"
                Me.dgridCredits.Visible = True
                Me.dgridCreditsBF.Visible = True

                Me.SplitContainer1.Panel2Collapsed = True

            End If

            'Added Comments/Review each transaction -Editable/Able for new on JournalDialog

            Me.AddButton.Visible = True
            Me.CloneButton.Visible = False

            Call LoadPayeeList(TransTypeID)

            Call GetSerialNo()
        End If

        'Me.CurrencyIDComboBox.SelectedIndex = -1
        'Me.CurrencyIDComboBox.Text = "-Filter Currency-"

    End Sub

    Private Sub TransTypeLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TransTypeLabel.Click

    End Sub

    Private Sub UsersComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UsersComboBox.SelectedIndexChanged

        'If FrmShown Then Call FilterJournals()
        If Not FrmShown Then Exit Sub

        If Me.UsersComboBox.SelectedIndex > -1 Then
            Dim myTransT As Integer = 0
            If Me.TransactionTypeComboBox.SelectedIndex = 0 Then myTransT = 0

            'Reset the ComboBox
            Me.SearchCriteriaComboBox.SelectedIndex = -1
            Me.NameTextBox.Text = ""
            Me.SearchCriteriaComboBox.Text = "-Search-"
            Me.SearchDateTimePicker.Visible = False
            Me.NameTextBox.Visible = True

            If Me.UsersComboBox.SelectedIndex = 0 Then


                ' If Me.TransactionTypeComboBox.SelectedIndex > -1 And Me.TransactionTypeComboBox.SelectedIndex < Titlecount Then


                If Me.TransactionTypeComboBox.SelectedIndex = 0 And Me.UsersComboBox.SelectedIndex = 0 Then

                    Me.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

                    Call Filter()
                    Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                    ' Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID <> 16 And TransTypeID <> 17 And CompanyID = " & MyCompanyID

                    Call Naming()
                    'Call FillUsers()
                    Call CalculateTotals()
                    'Call FillTransactionName()

                ElseIf Me.UsersComboBox.SelectedIndex = 0 Then

                    myTransT = Me.GetCurrentTransactionTypeID()

                    Call Filter()
                    Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID


                    '   Me.JournalBindingSource.Filter = "TransTypeID = " & myTransT & " And TransTypeID <> 16 And TransTypeID <> 17"

                    Call Naming()
                    'Call FillUsers()
                    Call CalculateTotals()
                    'Call FillTransactionName()

                End If


                '  End If

            Else

                ' If Me.TransactionTypeComboBox.SelectedIndex > -1 And Me.TransactionTypeComboBox.SelectedIndex < Titlecount Then
                Dim UserID As Integer = 0

                If Me.TransactionTypeComboBox.SelectedIndex = 0 Then myTransT = 0

                If Me.TransactionTypeComboBox.SelectedIndex = 0 Then
                    UserID = Me.GetCurrentUserID

                    Call Filter()
                    Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                    '  Me.JournalBindingSource.Filter = "StaffID =" & UserID & " And TransTypeID <> 16 And TransTypeID <> 17"
                    Call Naming()
                    'Call FillUsers()
                    'Call FillTransactionName()
                    Call CalculateTotals()

                Else
                    UserID = Me.GetCurrentUserID
                    myTransT = Me.GetCurrentTransactionTypeID()

                    Call Filter()
                    Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                    '  Me.JournalBindingSource.Filter = "StaffID = " & UserID & " And TransTypeID = " & myTransT
                    'Call FillUsers()
                    Call Naming()
                    Call CalculateTotals()
                    'Call FillTransactionName()

                End If


                '  End If

            End If

            Call GetSerialNo()

        End If

        'Me.CurrencyIDComboBox.SelectedIndex = -1
        'Me.CurrencyIDComboBox.Text = "-Select Currency-"


    End Sub


    Public Sub FilterDated()

        If MyValidate() Then
            Dim r As Integer = 0
            Dim StartDate As Date = Me.FromDateTimePicker.Value.Date
            Dim EndDate As Date = Me.ToDateTimePicker.Value.Date
            Dim usersID As Integer = 0
            Dim TTypeID As Integer = 0


            Dim i As Integer = 0
            Dim rws As Integer = Me.JournalDataGridView.RowCount



            If Me.TransactionTypeComboBox.SelectedIndex = -1 Then
                TTypeID = 0
            ElseIf Me.TransactionTypeComboBox.SelectedIndex = 0 Then
                TTypeID = 0
            Else
                TTypeID = Me.GetCurrentTransactionTypeID
            End If


            If Me.UsersComboBox.SelectedIndex = -1 Then
                usersID = 0

            ElseIf Me.UsersComboBox.SelectedIndex = 0 Then
                usersID = 0

            Else
                usersID = GetCurrentUserID()
            End If

            If Me.TransactionTypeComboBox.SelectedIndex = 0 And Me.UsersComboBox.SelectedIndex = 0 Then
                Me.JournalBindingSource.Filter = "Dated >= '" & StartDate & "' And Dated <= '" & EndDate & "'" & "And TransTypeID <> 16 And TransTypeID <> 17"
            ElseIf Me.TransactionTypeComboBox.SelectedIndex = 0 And Me.UsersComboBox.SelectedIndex > 0 Then

                Me.JournalBindingSource.Filter = "Dated >= '" & StartDate & "' And Dated <= '" & EndDate & "'" & "And StaffID =" & usersID & "TransTypeID <> 16 And TransTypeID <> 17"


            ElseIf Me.TransactionTypeComboBox.SelectedIndex = 0 And Me.UsersComboBox.SelectedIndex = -1 Then
                Me.JournalBindingSource.Filter = "Dated >= '" & StartDate & "' And Dated <= '" & EndDate & "'" & "TransTypeID <> 16 And TransTypeID <> 17"

            ElseIf Me.UsersComboBox.SelectedIndex = 0 And Me.TransactionTypeComboBox.SelectedIndex > 0 Then
                Me.JournalBindingSource.Filter = "Dated >= '" & StartDate & "' And Dated <= '" & EndDate & "'" & "And TransTypeID =" & TTypeID

            Else
                Me.JournalBindingSource.Filter = "Dated >= '" & StartDate & "' And Dated <= '" & EndDate & "'" & "And TransTypeID =" & TTypeID & "And StaffID =" & usersID
            End If

        End If


    End Sub

    Private Function MyValidate() As Boolean

        If Me.FromDateTimePicker.Value.Date > Me.ToDateTimePicker.Value.Date Then

            MainMDI.StatusLabel.Text = "'Start Date' should not be greater than 'End Date'"
            MainMDI.StatusLabel.ForeColor = Color.Red

        Else
            MyValidate = True
        End If

    End Function


    Private Sub LoadJournal()

        Dim JnSrchStr As String = ""
        Dim TransTypeID As Integer = 0
        If Me.TransactionTypeComboBox.SelectedIndex = -1 Then
            If Me.TransactionTypeComboBox.Focused Then System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Transaction Type"
            MainMDI.StatusLabel.ForeColor = Color.Red
            Exit Sub
        ElseIf Me.TransactionTypeComboBox.SelectedIndex > 0 Then
            TransTypeID = GetCurrentTransactionTypeID()
            JnSrchStr = "TransTypeID = " & TransTypeID
        End If

        Dim UserSrchStr As String = ""
        Dim UserID As Integer = 0
        If Me.UsersComboBox.SelectedIndex = -1 Then
            If Me.UsersComboBox.Focused Then System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select User"
            MainMDI.StatusLabel.ForeColor = Color.Red
            Exit Sub
        ElseIf Me.UsersComboBox.SelectedIndex > 0 Then
            UserID = GetCurrentUserID()
            UserSrchStr = "StaffID = " & UserID
        End If

        Dim SrchStr As String = ""

        Dim FirstOption As Boolean = True

        If JnSrchStr.Length > 0 Then
            SrchStr = JnSrchStr
            FirstOption = False
        End If

        If UserSrchStr.Length > 0 Then
            If FirstOption = False Then UserSrchStr = " And " & UserSrchStr
            SrchStr = SrchStr & UserSrchStr
            FirstOption = False
        End If


        Me.JournalBindingSource.Filter = SrchStr

    End Sub


    Private Sub FilterJournals()

        Dim myUser As String = ""
        Dim myTransType As String = ""

        If Me.UsersComboBox.SelectedIndex = -1 Then
            myUser = "StaffID = 0"
        Else
            myUser = "StaffID = " & Me.GetCurrentUserID
        End If

        If Me.TransactionTypeComboBox.SelectedIndex = -1 Then
            myTransType = "TransTypeID = 0"
        Else
            myTransType = "TransTypeID = " & Me.GetCurrentTransactionTypeID
        End If

        Dim Str As String = " WHERE " & myTransType & " And " & myUser

        Me.JournalBindingSource.Filter = Str

    End Sub


    Private Sub CalculateTotals()

        Dim i As Integer = 0
        Dim rws As Integer = Me.JournalDataGridView.RowCount
        Dim TotalBal As Double = 0.0

        If rws > 0 And _TransType <> 29 Then

            If Me.TransactionTypeComboBox.SelectedIndex = 0 Then

                Do While i < rws

                    Dim myBal As Double = Me.JournalDataGridView(Me.dgridTotalAmt.DisplayIndex, i).Value
                    Dim myDrCr As Integer = Me.JournalDataGridView(Me.JournalDataGridDrCrID.DisplayIndex, i).Value
                    Dim myRate As Double = 1
                    Dim isForward As Boolean = Me.JournalDataGridView(Me.dgvisForward.DisplayIndex, i).Value

                    If isForward = False Then

                        If myDrCr = 1 Then 'Debit
                            TotalBal += (myBal * myRate)
                        ElseIf myDrCr = 2 Then 'Credit
                            TotalBal += (myBal * myRate)
                        End If

                    Else
                        If myDrCr = 1 Then 'Debit
                            TotalBal += (myBal / myRate)
                        ElseIf myDrCr = 2 Then 'Credit
                            TotalBal += (myBal / myRate)
                        End If


                    End If

                    i += 1

                Loop

            Else
                Do While i < rws

                    Dim myBal As Double = Me.JournalDataGridView(Me.dgridTotalAmt.DisplayIndex, i).Value
                    Dim myDrCr As Integer = Me.JournalDataGridView(Me.JournalDataGridDrCrID.DisplayIndex, i).Value
                    Dim myRate As Double = 1
                    Dim isForward As Boolean = Me.JournalDataGridView(Me.dgvisForward.DisplayIndex, i).Value

                    If isForward = False Then

                        If myDrCr = 1 Then 'Debit
                            TotalBal += (myBal * myRate)
                        ElseIf myDrCr = 2 Then 'Credit
                            TotalBal += (myBal * myRate)
                        End If

                    Else
                        If myDrCr = 1 Then 'Debit
                            TotalBal += (myBal / myRate)
                        ElseIf myDrCr = 2 Then 'Credit
                            TotalBal += (myBal / myRate)
                        End If

                    End If

                    i += 1

                Loop

            End If


            Me.TotalAmountTextBox.Text = TotalBal
            FormatMe(Me.TotalAmountTextBox)
        Else
            Me.TotalAmountTextBox.Text = 0.0
            FormatMe(Me.TotalAmountTextBox)
        End If

    End Sub


    Private Sub TotalAmountTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TotalAmountTextBox.Leave
        FormatMe(Me.TotalAmountTextBox)
    End Sub

    Private Sub TotalAmountTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TotalAmountTextBox.TextChanged
        ValidateMe(Me.TotalAmountTextBox)
    End Sub

    Private Sub FromDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FromDateTimePicker.ValueChanged
        If FrmShown Then

            If MyValidate() Then

                'Reset the ComboBox
                Me.SearchCriteriaComboBox.SelectedIndex = -1
                Me.NameTextBox.Text = ""
                Me.SearchCriteriaComboBox.Text = "-Search-"
                Me.SearchDateTimePicker.Visible = False
                Me.NameTextBox.Visible = True

                Call Filter()
                Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID
                ' Call FilterDated()
                Call CalculateTotals()
                Call Naming()
                'Call FillUsers()
                'Call FillTransactionName()
                Call GetSerialNo()
            End If
        End If
    End Sub

    Private Sub ToDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToDateTimePicker.ValueChanged
        If FrmShown Then

            If MyValidate() Then

                'Reset the ComboBox
                Me.SearchCriteriaComboBox.SelectedIndex = -1
                Me.NameTextBox.Text = ""
                Me.SearchCriteriaComboBox.Text = "-Search-"
                Me.SearchDateTimePicker.Visible = False
                Me.NameTextBox.Visible = True

                Call Filter()
                Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID
                '  Call FilterDated()
                Call CalculateTotals()
                Call Naming()
                'Call FillUsers()
                'Call FillTransactionName()
                Call GetSerialNo()
            End If
        End If
    End Sub

    Private Sub NotesReportsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NotesReportsButton.Click

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
            Exit Sub
        End If

        rptMyID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
        rptJournNo = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalNo.DisplayIndex).Value
        '   Dim TableID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTableID.DisplayIndex).Value

        Dim TransTypeID As Integer = 0

        If Me.TransactionTypeComboBox.SelectedIndex > 0 Then
            TransTypeID = Me.GetCurrentTransactionTypeID
        End If


        Select Case TransTypeID

            'Select TransType
            'Case 1, 8
            '    MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value

            '    frmDeliveryNote.Close()
            '    Call OpenChildForm(frmDeliveryNote)
            'Case 2, 14, 4
            '    MySelectID = Me.JournalDataGridView.CurrentRow.Cells(dSuppilerID).Value

            '    frmGoodsReceivedNote.Close()
            '    Call OpenChildForm(frmGoodsReceivedNote)

        End Select

    End Sub

    Private Sub ConvertButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConvertButton.Click

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
            Dim MyTransAct As Integer = Me.JournalDataGridView.CurrentRow.Cells(dActID).Value
            Dim MyTransClass As Integer = Me.JournalDataGridView.CurrentRow.Cells(dClassID).Value
            Dim MySupplier As Integer = Me.JournalDataGridView.CurrentRow.Cells(dSuppilerID).Value
            Dim MyCustomer As Integer = Me.JournalDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyDepositTo As Integer = Me.JournalDataGridView.CurrentRow.Cells(dDepositToID).Value
            Dim MyPymtMtd As Integer = Me.JournalDataGridView.CurrentRow.Cells(dPymtMtdID).Value
            Dim isApproved As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvApproved.DisplayIndex).Value

            'Dim frm As New TransactionConversion

            'Select Case _jTransType
            '    Case 29
            '        frm.TransTypeBindingSource.Filter = "TransTypeID IN (2, 14)"
            '    Case 20, 7
            '        frm.TransTypeBindingSource.Filter = "TransTypeID IN (1, 8)"
            'End Select

            'frm.ShowDialog()

            'If Not frm.Completed Then
            '    MainMDI.StatusLabel.Text = "Conversion Process aborted"
            '    frm = Nothing
            '    Exit Sub
            'End If

            'Select Case frm.ConvertToComboBox.SelectedValue
            '    Case 1
            '        OperationID = 1 'Add
            '        _TableID = 1 'Customer
            '        _TransType = 1 'Invoice
            '        _JCrDrID = 1 'Debit
            '        _JDCrDrID = 2 'Credit
            '        _Posting = True 'Account Posting
            '        _ClosedFY = False 'Closed FY
            '        Journ = "Invoice"
            '        JournNoGen = "Inv"
            '    Case 8
            '        OperationID = 1 'Add
            '        'Assign Values
            '        _TableID = 1 'Customer
            '        _TransType = 8 'Cash Sales
            '        _JCrDrID = 1 'Debit
            '        _JDCrDrID = 2 'Credit
            '        _Posting = True 'Account Posting
            '        _ClosedFY = False 'Closed FY
            '        Journ = "Cash Sales"
            '        JournNoGen = "CS "
            '    Case 2
            '        OperationID = 1 'Add
            '        'Assign Values
            '        _TableID = 2
            '        _TransType = 2 'PO
            '        _JCrDrID = 2 'Credit
            '        _JDCrDrID = 1 'Debit
            '        _Posting = True 'Account Posting
            '        _ClosedFY = False 'Closed FY
            '        Journ = "Purchase Order"
            '        JournNoGen = "PO "
            '    Case 14
            '        OperationID = 1 'Add
            '        _TableID = 2
            '        _TransType = 14 'Cash Purchase
            '        _JCrDrID = 2 'Credit
            '        _JDCrDrID = 1 'Debit
            '        _Posting = True 'Account Posting
            '        _ClosedFY = False 'Closed FY
            '        Journ = "Cash Purchase "
            '        JournNoGen = "CP "
            'End Select
            'frm = Nothing

            chPayeeID = Me.JournalDataGridView.CurrentRow.Cells(dNameID).Value
            chPayeeTyp = Me.JournalDataGridView.CurrentRow.Cells(ClientID).Value

            Call CloneJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()
            'Call FillUsers()

        End If


    End Sub



    Private Sub SearchItemToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchItemToolStripMenuItem.Click

    End Sub

    Private Sub DeleteRowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteRowToolStripMenuItem.Click


    End Sub

    Dim mySrchStr As String = ""

    Private Sub Filter()

        Dim SrchStr As String = ""

        Dim TransTypeID As Integer = 0
        Dim UserID As Integer = 0
        Dim PayeeID As Integer = 0
        Dim CurrID As Integer = 0
        'Dim myStartDate As Date = Me.FromDateTimePicker.Value.Date
        'Dim myEndDate As Date = Me.ToDateTimePicker.Value.Date

        'Initiate the IDs
        Dim TransStr As String = "TransTypeID = 0"
        Dim UserStr As String = "StaffID = 0"
        Dim PayeeStr As String = ""
        If _TableID = 1 Then PayeeStr = "CustomerID = 0" Else PayeeStr = "ProviderID = 0"
        Dim CurrStr As String = "CurrencyID = 0"

        Dim PyMthdStr As String = ""
        Dim PyMethodID As Integer = 0

        'Get the Values
        If Me.TransactionTypeComboBox.SelectedIndex = 0 Then
            TransTypeID = 0
        Else
            TransTypeID = GetCurrentTransactionTypeID()
        End If

        If _SearchJournalID > 0 Then TransTypeID = 8

        If TransTypeID = 0 Or TransTypeID = -1 Then
            TransStr = "TransTypeID > 0"
        ElseIf TransTypeID > -1 Then
            TransStr = "TransTypeID = " & TransTypeID
        End If

        If Me.UsersComboBox.SelectedIndex = 0 Then
            UserID = 0
        Else
            UserID = GetCurrentUserID()
        End If

        If UserID = 0 Or UserID = -1 Then
            UserStr = "StaffID > 0"
        ElseIf UserID > -1 Then
            UserStr = "StaffID = " & UserID
        End If

        If Me.PayeeIDComboBox.SelectedIndex = 0 Or Me.PayeeIDComboBox.SelectedIndex = -1 Then 'PayeeID
            PayeeID = 0
        Else
            PayeeID = GetCurrentPayeeID()
        End If



        If Me.TransactionTypeComboBox.SelectedIndex = 0 Or Me.TransactionTypeComboBox.SelectedIndex = -1 Then
            If PayeeID = 0 Then
                PayeeStr = "NameID > -1"
            ElseIf PayeeID > -1 Then
                PayeeStr = "NameID = " & PayeeID
            End If
        Else
            If _TableID = 1 Or _TableID = 4 Then
                If PayeeID = 0 Then
                    PayeeStr = "CustomerID > 0"
                ElseIf PayeeID > -1 Then
                    PayeeStr = "CustomerID = " & PayeeID
                End If
            ElseIf _TableID = 2 Then
                If PayeeID = 0 Then
                    PayeeStr = "ProviderID > 0"
                ElseIf PayeeID > -1 Then
                    PayeeStr = "ProviderID = " & PayeeID
                End If
            Else
                If PayeeID = 0 Then
                    PayeeStr = "NameID > -1"
                ElseIf PayeeID > -1 Then
                    PayeeStr = "NameID = " & PayeeID
                End If
            End If

        End If


        If Me.CurrencyIDComboBox.SelectedIndex = 0 Then
            CurrID = 0
        Else
            CurrID = GetCurrentCurrencyID()
        End If

        If CurrID = 0 Or CurrID = -1 Then
            CurrStr = "CurrencyID > -1"
        ElseIf CurrID > -1 Then
            CurrStr = "CurrencyID = " & CurrID
        End If

        mySrchStr = ""

        If Me.PayMethodIDComboBox.SelectedIndex = 0 Then
            PyMethodID = 0
        Else
            PyMethodID = GetCurrentPayMethod()
        End If

        If PyMethodID = 0 Or PyMethodID = -1 Then
            PyMthdStr = " PymtMethodID > 0"
        ElseIf PyMethodID > -1 Then
            PyMthdStr = " PymtMethodID = " & PyMethodID
        End If

        'Dim mySDated As Date = DateAdd(DateInterval.Day, -1, myStartDate.Date)
        'Dim myEDated As Date = DateAdd(DateInterval.Day, 1, myEndDate.Date)

        'If TransTypeID = 5 Or TransTypeID = 8 Or TransTypeID = 14 Or TransTypeID = 3 Then
        '    SrchStr = "And " & PyMthdStr & " And Dated >= #" & mySDated & "#" & " And Dated <= #" & myEDated & "#"

        'Else
        '    SrchStr = " And Dated >= #" & mySDated & "#" & " And Dated <= #" & myEDated & "#"

        'End If

        Dim myStartDate As Date = Me.FromDateTimePicker.Value.Date
        Dim myEndDate As Date = Me.ToDateTimePicker.Value.Date

        ' Set start time to 00:00:00 and end time to 23:59:59 of the selected date
        Dim mySDated As Date = myStartDate ' This will include 00:00:00
        Dim myEDated As Date = myEndDate.AddDays(1).AddSeconds(-1) ' This gives 23:59:59

        If TransTypeID = 5 Or TransTypeID = 8 Or TransTypeID = 14 Or TransTypeID = 3 Then
            SrchStr = "And " & PyMthdStr & " And Dated >= #" & mySDated & "#" & " And Dated <= #" & myEDated & "#"
        Else
            SrchStr = " And Dated >= #" & mySDated & "#" & " And Dated <= #" & myEDated & "#"
        End If

        '  mySrchStr = TransStr & " And " & UserStr & " And " & PayeeStr & " And " & CurrStr & " And " & SrchStr
        If Me.ApprovedRadioButton.Checked Then

            mySrchStr = TransStr & " And " & UserStr & " And " & PayeeStr & " And " & CurrStr & SrchStr & " And Approved = True"

        ElseIf Me.NotApprovedRadioButton.Checked Then
            mySrchStr = TransStr & " And " & UserStr & " And " & PayeeStr & " And " & CurrStr & SrchStr & " And Approved = False"

        Else
            mySrchStr = TransStr & " And " & UserStr & " And " & PayeeStr & " And " & CurrStr & SrchStr

        End If


    End Sub
    Private Sub ItemCodeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NameTextBox.TextChanged


        Dim SrchField As String = ""

        If Me.SearchCriteriaComboBox.SelectedIndex > -1 Then
            Dim TransTypeID As Integer = 0
            Dim UserID As Integer = 0
            Dim ToStartDate As Date = Date.Today()
            Dim FromStartDate As Date = Date.Today()

            Select Case Me.SearchCriteriaComboBox.SelectedIndex

                Case 5 'Currency
                    SrchField = "CurrencyID"

                    If Me.NameTextBox.Text <> "" And SrchField <> "" Then

                        Me.JournalBindingSource.Filter = SrchField & " EQUALS '" & Me.NameTextBox.Text & "%'"
                    Else
                        Me.JournalBindingSource.Filter = mySrchStr & "And Active = 1 And CompanyID = " & MyCompanyID
                    End If
                Case 6 'Name

                    SrchField = "Name"


                Case 2 'Date
                    SrchField = "Dated"
                    Dim myDated As Date = Me.SearchDateTimePicker.Value.Date
                    If SrchField <> "" Then
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Dated = #" & myDated & "#"
                    Else
                        Me.JournalBindingSource.Filter = mySrchStr & "And Active = 1 And CompanyID = " & MyCompanyID

                    End If

                Case 0 'RefNo
                    SrchField = "JournalNo"

                    If Me.NameTextBox.Text <> "" And SrchField <> "" Then

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And " & SrchField & " LIKE '%" & Me.NameTextBox.Text & "%'"
                    Else
                        Me.JournalBindingSource.Filter = mySrchStr & "And Active = 1 And CompanyID = " & MyCompanyID
                    End If

                Case 3 'Amount
                    SrchField = "TotalAmt"
                    If IsNumeric(Me.NameTextBox.Text) And Me.NameTextBox.Text <> "" Then
                        Dim myAmt As Double = CDec(Me.NameTextBox.Text)
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And " & SrchField & " = " & myAmt
                    Else
                        Me.JournalBindingSource.Filter = mySrchStr & "And Active = 1 And CompanyID = " & MyCompanyID
                    End If

                Case 1 'Memo
                    SrchField = "Memo"
                    If Me.NameTextBox.Text <> "" And SrchField <> "" Then
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And " & SrchField & " LIKE '%" & Me.NameTextBox.Text & "%'"
                    Else
                        Me.JournalBindingSource.Filter = mySrchStr & "And Active = 1 And CompanyID = " & MyCompanyID

                    End If
            End Select

        Else

        End If

        Call Naming()
        'Call FillUsers()
        'Call FillTransactionName()
        Call CalculateTotals()
        Call GetSerialNo()
    End Sub

    Private Sub SearchCriteriaComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchCriteriaComboBox.SelectedIndexChanged
        If FrmShown Then
            If Me.SearchCriteriaComboBox.SelectedIndex > -1 Then

                Select Case Me.SearchCriteriaComboBox.SelectedIndex

                    Case 5 'Currency
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True
                    Case 6 'Name
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True

                    Case 2 'Date
                        Me.SearchDateTimePicker.Visible = True
                        Me.NameTextBox.Visible = False
                        Me.SearchDateTimePicker.Value = Date.Today()

                    Case 0 'RefNo
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True

                    Case 3 'Amount
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True

                    Case 1 'Memo
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True

                End Select

            End If
        End If
    End Sub

    Private Sub NameComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayeeIDComboBox.SelectedIndexChanged

        If FrmShown Then
            If Me.PayeeIDComboBox.SelectedIndex > -1 Then

                'Reset the ComboBox
                Me.SearchCriteriaComboBox.SelectedIndex = -1
                Me.NameTextBox.Text = ""
                Me.SearchCriteriaComboBox.Text = "-Search-"
                Me.SearchDateTimePicker.Visible = False
                Me.NameTextBox.Visible = True


                Call Filter()
                Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID
                'Call LoadGrid()
                Call GetSerialNo()
                Call Naming()
                'Call FillUsers()
                Call CalculateTotals()
                'Call FillTransactionName()

            End If
        End If

    End Sub

    Private Sub CurrencyIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrencyIDComboBox.SelectedIndexChanged

        If FrmShown Then

            If Me.CurrencyIDComboBox.SelectedIndex > -1 Then

                'Reset the ComboBox
                Me.SearchCriteriaComboBox.SelectedIndex = -1
                Me.NameTextBox.Text = ""
                Me.SearchCriteriaComboBox.Text = "-Search-"
                Me.SearchDateTimePicker.Visible = False
                Me.NameTextBox.Visible = True


                Call Filter()
                Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID
                '  Call LoadGrid()
                Call GetSerialNo()
                Call Naming()
                'Call FillUsers()
                Call CalculateTotals()
                'Call FillTransactionName()

            End If

        End If
    End Sub

    Private Sub LoadGrid()

        Dim TransID As Integer = 0
        Dim UserID As Integer = 0
        Dim NameID As Integer = 0
        Dim CurrencyID As Integer = 0
        Dim StartDated As Date = Me.FromDateTimePicker.Value.Date
        Dim FromDated As Date = Me.ToDateTimePicker.Value.Date

        If Me.TransactionTypeComboBox.SelectedIndex > 0 Then TransID = Me.GetCurrentTransactionTypeID
        If Me.UsersComboBox.SelectedIndex > 0 Then UserID = Me.GetCurrentUserID
        If Me.PayeeIDComboBox.SelectedIndex > -1 Then NameID = Me.GetCurrentPayeeID
        If Me.CurrencyIDComboBox.SelectedIndex > 0 Then CurrencyID = Me.GetCurrentCurrencyID

        Dim CurrSchr As String = "CurrencyID = 0"
        Dim UserStr As String = "StaffID = 0"
        Dim TransStr As String = "TransTypeID = 0"
        Dim NameStr As String = ""

        If _TableID = 1 Then
            NameStr = "CustomerID = 0"
        ElseIf _TableID = 2 Then
            NameStr = "ProviderID = 0"
        End If

        If CurrencyID = 0 Then
            CurrSchr = "CurrencyID > 0"
        ElseIf CurrencyID > 0 Then
            CurrSchr = "CurrencyID = " & CurrencyID
        End If

        If TransID = 0 Then
            TransStr = "TransTypeID > 0"
        ElseIf TransID > 0 Then
            TransStr = "TransTypeID = " & TransID
        End If

        If UserID = 0 Then
            UserStr = "StaffID > 0"
        ElseIf UserID > 0 Then
            UserStr = "StaffID = " & UserID
        End If


        If _TableID = 1 Then
            If NameID = 0 Then
                NameStr = "CustomerID > 0"
            ElseIf NameID > 0 Then
                NameStr = "CustomerID = " & NameID
            End If
        ElseIf _TableID = 2 Then
            If NameID = 0 Then
                NameStr = "ProviderID > 0"
            ElseIf NameID > 0 Then
                NameStr = "ProviderID = " & NameID
            End If

        End If

        If _TableID = 1 Then
            SrchStr = CurrSchr & " And " & TransStr & " And " & UserStr & " And " & NameStr
        ElseIf _TableID = 2 Then
            SrchStr = CurrSchr & " And " & TransStr & " And " & UserStr & " And " & NameStr
        Else
            SrchStr = CurrSchr & " And " & TransStr & " And " & UserStr
        End If

        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)

        Me.JournalBindingSource.Filter = SrchStr

        'Call FillTransactionName()
        Call CalculateTotals()
        Call Naming()
        'Call FillUsers()
    End Sub

    Private Sub JournalDataGridView_RowsAdded(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowsAddedEventArgs) Handles JournalDataGridView.RowsAdded
        Call GetSerialNo()
    End Sub




    Private Sub JournalDataGridView_Sorted(ByVal sender As Object, ByVal e As System.EventArgs) Handles JournalDataGridView.Sorted
        If FrmShown Then Call GetSerialNo()
    End Sub

    Private Sub JournalButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles JournalButton.Click

        If Me.JournalDataGridView.SelectedRows.Count > 0 Or Me.JournalDataGridView.SelectedCells.Count > 0 Then

            'Dim frm As New JournalEdit
            'Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
            'frm.JournalID = MyID
            'frm.ShowDialog()
            'frm = Nothing

        End If

    End Sub

    Private Sub CodeLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CodeLabel.Click

    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub

    Private Sub SearchDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchDateTimePicker.ValueChanged
        If FrmShown Then
            If Me.SearchCriteriaComboBox.SelectedIndex > -1 Then
                Dim SrchField As String = ""

                Select Case Me.SearchCriteriaComboBox.SelectedIndex

                    Case 5 'Currency
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True
                    Case 6 'Name
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True
                    Case 2 'Date
                        SrchField = "Dated"
                        Dim myDated As Date = Me.SearchDateTimePicker.Value.Date
                        If SrchField <> "" Then
                            Call Filter()
                            Me.JournalBindingSource.Filter = mySrchStr & " And Dated = #" & myDated & "#"
                        Else
                            Me.JournalBindingSource.Filter = mySrchStr & "And Active = 1 And CompanyID = " & MyCompanyID
                        End If

                    Case 0 'RefNo
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True

                    Case 3 'Amount
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True

                    Case 1 'Memo
                        Me.SearchDateTimePicker.Visible = False
                        Me.NameTextBox.Visible = True

                End Select
                Call Naming()
                'Call FillUsers()
                'Call FillTransactionName()
                Call CalculateTotals()
                Call GetSerialNo()
            End If
        End If
    End Sub

    Dim isThermal As Boolean = False

    Private Sub PrinterButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrinterButton.Click
        If Me.PrinterButton.Text = "Normal" Then
            Me.PrinterButton.Text = "Thermal"
            jisThermalPrint = True
            isThermal = True

            Me.PrinterButton.BackColor = Color.OrangeRed
        Else
            Me.PrinterButton.Text = "Normal"
            jisThermalPrint = False
            isThermal = False

            Me.PrinterButton.BackColor = Color.Teal

        End If

    End Sub

    Private Sub ViewAttachmentButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewAttachmentButton.Click
        If Me.JournalDataGridView.RowCount = 0 Then

            Beep()
            MainMDI.StatusLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "No transaction exists"
            Exit Sub
        End If

        Dim JournalID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value

        Dim fr As New DisplayIage
        fr.ApprovalID = JournalID
        fr.ShowDialog()

    End Sub

    Private Sub ApprovedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ApprovedRadioButton.CheckedChanged

    End Sub

    Private Sub NotApprovedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NotApprovedRadioButton.CheckedChanged

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Me.NotesReportsButton.Visible = False

        If Not FrmShown Then Exit Sub

        If Me.TransactionTypeComboBox.SelectedIndex > -1 And Me.TransactionTypeComboBox.SelectedIndex <= Titlecount Then

            Dim myUserID As Integer = 0
            Dim myTransType As String = ""
            Dim TransTypeID As Integer = 0

            Me.SearchCriteriaComboBox.Enabled = True
            Me.NameTextBox.Enabled = True
            Me.SearchGroupBox.Enabled = True

            If Me.UsersComboBox.SelectedIndex = -1 Then
                myUserID = 0
            ElseIf Me.UsersComboBox.SelectedIndex > 0 Then
                myUserID = Me.GetCurrentUserID()

            ElseIf Me.UsersComboBox.SelectedIndex = 0 Then
                myUserID = 0
            End If

            If Me.TransactionTypeComboBox.SelectedIndex = 0 Then
                TransTypeID = 0
            Else
                TransTypeID = Me.GetCurrentTransactionTypeID
            End If


            Me.ConvertButton.Visible = False

            dJID = Me.dgridJournalID.DisplayIndex
            dActID = Me.dgridAccountID.DisplayIndex
            dClassID = Me.JournalDataGridClassID.DisplayIndex
            dSuppilerID = Me.dgvsProviderID.DisplayIndex
            dCustomerID = Me.JournalDataGridCustomerID.DisplayIndex
            dDepositToID = Me.dgridActDepositedTo.DisplayIndex
            dPymtMtdID = Me.JournalDataGridPymtMethodID.DisplayIndex
            dPostedID = Me.JournalDataGridPosted.DisplayIndex
            dNameID = Me.dgridNameID.DisplayIndex

            'Added
            dApproved = Me.dgvApproved.DisplayIndex


            dTransTypeID = Me.dgvTransTypeID.DisplayIndex

            ClientID = Me.JournalDataGridTableID.DisplayIndex

            'Reset the Search
            Me.SearchCriteriaComboBox.SelectedIndex = -1
            Me.NameTextBox.Text = ""
            Me.SearchCriteriaComboBox.Text = "-Search-"
            Me.SearchDateTimePicker.Visible = False
            Me.NameTextBox.Visible = True
            Me.JournalBindingSource.Sort = "Dated DESC, JournalID DESC"
            Me.dgvBillNo.Visible = False
            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)

            Me.JournalDataGridCustomerID.Visible = False


            If TransTypeID > 0 Then

                Select Case TransTypeID

                    Case 0 'AllTransactions

                    Case 1 'Invoice

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "   Delivery Note"
                        Dim CurTitleNam As String = ""
                        If CoProductID = 2 Then
                            MainMDI.StatusLabel.Text = "Donor Obligations ... "
                            CurTitleNam = " Donor Obligations"
                            _TableID = 4 'Customer
                            Journ = "Donor Obligations"
                            JournNoGen = "Obl"
                            Me.dgridTotalAmt.HeaderText = "Amount Obligated"


                        Else
                            MainMDI.StatusLabel.Text = "Member Pledges... "
                            CurTitleNam = " Member Pledges"
                            _TableID = 1 'Customer
                            Journ = "Member Pledges"
                            JournNoGen = "Inv"
                            Me.dgridTotalAmt.HeaderText = "Amount Pledged"


                        End If
                        'Assign Values
                        _TransType = 1 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.JournalDataGridTableID.Visible = False


                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = True

                        Me.PrintButton.Visible = True

                        Me.CloneButton.Visible = False
                        Me.EditButton.Visible = False

                        Call Filter()

                        Me.JournalBindingSource.Filter = mySrchStr & " And " & "Active = 1 And TableID IN(1, 4) And CompanyID = " & MyCompanyID

                        If CoProductID = 2 Then
                            Me.Text = " Donor Obligations"
                            Me.dgridJournalNo.HeaderText = "Obligations No"
                        Else
                            Me.Text = " Member Pledges"
                            Me.dgridJournalNo.HeaderText = "Pledge No"

                        End If

                        Call Naming()
                        'Call FillUsers()

                        Call CalculateTotals()
                        '  Call LoadPayeeList(TransTypeID)

                        Me.SplitContainer1.Panel2Collapsed = False

                        Me.JournalDataGridCustomerID.Visible = True


                    Case 13

                        Me.NotesReportsButton.Visible = False
                        Me.NotesReportsButton.Text = "   Delivery Note"
                        Dim CurTitleNam As String = ""

                        MainMDI.StatusLabel.Text = "Employee Items Issuances... "
                        CurTitleNam = "  Employee Items Issuances... "
                        _TableID = 8 'Customer
                        Journ = "Employee Items Issuances... "
                        JournNoGen = "SII"
                        Me.dgridTotalAmt.HeaderText = "Amount Value"


                        'Assign Values
                        _TransType = 13 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.JournalDataGridTableID.Visible = False


                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False

                        Me.PrintButton.Visible = True

                        Me.CloneButton.Visible = False
                        Me.EditButton.Visible = False
                        Call Filter()

                        Me.JournalBindingSource.Filter = mySrchStr & " And " & "Active = 1 And TableID =  8"
                        Me.Text = " Employee Item Issuances"
                        Me.dgridJournalNo.HeaderText = "Issuance No"


                        Call Naming()

                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.EditButton.Visible = True
                    Case 2 'Purchase Order

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "Goods Received Note"

                        MainMDI.StatusLabel.Text = "Purchase Orders ... "

                        Dim CurTitleNam As String = " Purchase Orders"
                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 2 'PO
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Purchase Order"
                        JournNoGen = "PO "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.NotesReportsButton.Visible = True
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        Me.Text = " Purchase Orders"
                        Me.dgridJournalNo.HeaderText = "PO No"




                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Call Naming()
                        'Call FillUsers()
                        Call CalculateTotals()
                        ' 'Call FillTransactionName()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.JournalDataGridCustomerID.Visible = False

                        Me.dgvsProviderID.Visible = True

                    Case 3 'Pay Bill

                        MainMDI.StatusLabel.Text = "Payments made ... "

                        Dim CurTitleNam As String = " Payments made"

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 3 'Pay Bill
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Pay Bill "
                        JournNoGen = "PB "


                        Select Case CoProductID

                            Case 1
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                            Case 2
                                If LoginGroupID = 5 Then Me.ReverseButton.Visible = True
                            Case 3
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                        End Select

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 3 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 3 And TableID = 2 And CompanyID = " & MyCompanyID
                        'End If

                        Me.SplitContainer1.Panel2Collapsed = False

                        Me.EditButton.Visible = False
                        Me.CloneButton.Visible = False
                        Me.Text = " Payments made"
                        Me.dgridJournalNo.HeaderText = "Ref. No"

                        Me.dgridTotalAmt.HeaderText = "Amount Received"
                        Me.JournalDataGridTableID.Visible = False

                        Me.dgridisReversed.Visible = False
                        '.dgridisReverse.Visible = True



                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.JournalDataGridCustomerID.Visible = False


                    Case 4 'Bill

                        MainMDI.StatusLabel.Text = "Bills ... "

                        Dim CurTitleNam As String = " Bills"
                        Me.SplitContainer1.Panel2Collapsed = False

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 4 'Bill
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Bill "
                        JournNoGen = "Bill "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then

                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 4 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 4 And TableID = 2 And CompanyID = " & MyCompanyID

                        '  End If
                        Me.Text = " Bills"
                        Me.dgridJournalNo.HeaderText = "Bill No"
                        Me.EditButton.Text = "Details"
                        Me.CloneButton.Visible = False



                        Me.ExportButton.Visible = False
                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 5 'Receive Payment

                        MainMDI.StatusLabel.Text = "Payments Received ... "

                        Dim CurTitleNam As String = " Payments Received"

                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 5 'Receive Payment
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Receive Payment"
                        JournNoGen = "RP "

                        ' If RoleID = 1 Then Me.ReverseButton.Visible = True
                        Select Case CoProductID
                            Case 1
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                            Case 2
                                If LoginGroupID = 5 Then Me.ReverseButton.Visible = True Else Me.ReverseButton.Visible = False
                            Case 3
                                If RoleID = 1 Then Me.ReverseButton.Visible = True
                        End Select


                        If CoProductID = 2 Then Me._jTableID = 4 Else Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        'Test Code

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 5 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 5 And TableID = 1 And CompanyID = " & MyCompanyID
                        'End If


                        Me.EditButton.Visible = False
                        Me.CloneButton.Visible = False

                        Me.Text = " Payments Received"
                        Me.dgridJournalNo.HeaderText = "Ref. No"
                        Me.dgridCredits.Visible = True
                        Me.dgridCreditsBF.Visible = True

                        Me.dgridTotalAmt.HeaderText = "Amount Received"
                        Me.JournalDataGridTableID.Visible = False

                        Me.dgridisReversed.Visible = True
                        '.dgridisReverse.Visible = True


                        '  
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 6 'Item Receiptcount

                        MainMDI.StatusLabel.Text = "Item Receipts ... "

                        Dim CurTitleNam As String = " Item Receipts"

                        'Assign Values
                        _TableID = 2
                        _TransType = 6 'Item Receipt
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Item Receipt "
                        JournNoGen = "Rcp "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen


                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 6 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 6 And TableID = 2 And CompanyID = " & MyCompanyID

                        '  End If
                        Me.Text = " Item Receipts"
                        Me.dgridJournalNo.HeaderText = "Receipt No"
                        Me.ViewButton.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 7 'SalesOrder


                        Me.ConvertButton.Visible = True

                        MainMDI.StatusLabel.Text = "Recieved Orders ... "

                        Dim CurTitleNam As String = " Credit Memos Issued"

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

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False




                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 7 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 7 And TableID = 1 And CompanyID = " & MyCompanyID

                        ' End If
                        Me.Text = " Recieved Orders"
                        Me.dgridJournalNo.HeaderText = "Order No"
                        Me.NotesReportsButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False


                    Case 8 'CashSales

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "   Delivery    Note"
                        Me.dgvBillNo.Visible = False
                        MainMDI.StatusLabel.Text = "Tithes and Offerings ... "

                        Dim CurTitleNam As String = " Tithes && Offerings"
                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 8 'Cash Sales
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Tithes && Offerings"
                        JournNoGen = "CS "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.ReverseButton.Visible = False
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = True
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 8 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 8 And TableID = 1 And CompanyID = " & MyCompanyID

                        ' End If

                        Me.Text = " Tithes && Offerings"
                        Me.dgridJournalNo.HeaderText = "Receipt No"
                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                        Me.JournalDataGridCustomerID.Visible = True


                    Case 9 'Bank Deposit

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 9 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 9 And CompanyID = " & MyCompanyID
                        'End If
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 10 'Bank Transfer

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 10 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 10 And CompanyID = " & MyCompanyID
                        'End If
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID


                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 11 'Credit Memo

                        MainMDI.StatusLabel.Text = "Credit Memos ... "

                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 11 'Credit Memo
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Credit Memo"
                        JournNoGen = "CrM "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID
                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 11 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 11 And TableID = 1 And CompanyID = " & MyCompanyID

                        'End If
                        Me.Text = " Credit Memos Issued"
                        Me.dgridJournalNo.HeaderText = "Ref. No"


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                    Case 33
                        MainMDI.StatusLabel.Text = "Employee Items Returns..."

                        'Assign Values
                        _TableID = 8 'Customer
                        _TransType = 33 'Credit Memo
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Employee Items Returns"
                        JournNoGen = "EIR "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 8 And CompanyID = " & MyCompanyID
                        Me.Text = " Employee Items Returns"
                        Me.dgridJournalNo.HeaderText = "Return No"


                        Call Naming()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False
                    Case 12 'DebitMemo TableID2

                        MainMDI.StatusLabel.Text = "Debit Memo ... "

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 12 'Debit Memo
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Debit Memo"
                        JournNoGen = "DrM "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 12 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 12 And TableID = 2 And CompanyID = " & MyCompanyID
                        'End If

                        Me.Text = " Debit Memos Issued"
                        Me.dgridJournalNo.HeaderText = "Ref. No"



                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True

                        Call Naming()

                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()

                        Me.SplitContainer1.Panel2Collapsed = False



                    Case 14 'CashPurchases

                        Me.NotesReportsButton.Visible = True
                        Me.NotesReportsButton.Text = "Goods Received Note"

                        MainMDI.StatusLabel.Text = "Direct Expenses... "

                        Dim CurTitleNam As String = " Direct Expenses"

                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 14 'Cash Purchase
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Direct Expense "
                        JournNoGen = "CP "


                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 14 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 14 And TableID = 2 And CompanyID = " & MyCompanyID

                        '  End If
                        Me.Text = " Direct Expense"
                        Me.dgridJournalNo.HeaderText = "Ref. No"



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = True
                        Me.PrintButton.Visible = True

                        Me.dgvsProviderID.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 15 'Direct Debit

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 15 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 15 And CompanyID =" & MyCompanyID

                        'End If
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 16 'Capitalisation
                        _TableID = 0 'Supplier

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()

                    Case 17 'Amortisation

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        ' Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 17 And CompanyID = " & MyCompanyID
                        Call CalculateTotals()
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.PrintButton.Visible = False

                    Case 18 'Bank Charges

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 18 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 18 And CompanyID = " & MyCompanyID

                        ' End If
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 19 'Bank Interest

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 19 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 19 And CompanyID = " & MyCompanyID

                        ' End If
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 20 'Estimate

                        Me.ConvertButton.Visible = True

                        Dim CurTitleNam As String = " Quotations"

                        MainMDI.StatusLabel.Text = "Quotations ... "

                        'Assign Values
                        _TableID = 1 'Customer
                        _TransType = 20 'Estimate
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Quotation"
                        JournNoGen = "Est "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen


                        Me.dgridTotalAmt.HeaderText = "Amount"
                        Me.JournalDataGridTableID.Visible = False



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True
                        Me.CloneButton.Enabled = False
                        'TODO: Filter the Records based on the user Privilege

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 20 And TableID = 1 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID

                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 20 And TableID = 1 And CompanyID = " & MyCompanyID

                        'End If
                        Me.Text = " Quotations"
                        Me.dgridJournalNo.HeaderText = "Ref. No"


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 21 'Write Cheque

                        MainMDI.StatusLabel.Text = "Cheques... "

                        Me.Text = "Cheques"

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 21 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 21 And CompanyID = " & MyCompanyID

                        'End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 22 'Make Refund

                        MainMDI.StatusLabel.Text = "Refunds ... "

                        Me.Text = "Make Refunds..."
                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 22 And CompanyID = " & MyCompanyID & " And StaffID =" & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 22 And CompanyID = " & MyCompanyID

                        '   End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 23 'Receive Refund

                        MainMDI.StatusLabel.Text = "Recieve Refund..."
                        Me.Text = "Recieve Refunds"

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 23 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 23 And CompanyID =" & MyCompanyID

                        'End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = True

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 24 'Bank Interest Earned

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 24 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 24 And CompanyID = " & MyCompanyID
                        '   End If

                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 25 'None Posting

                        Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 25 And CompanyID =" & MyCompanyID
                        Call CalculateTotals()
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False


                    Case 26 'Capital Reverse

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 26 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 26 And CompanyID = " & MyCompanyID
                        'End If
                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 27 'ContraEntries

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID


                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 27 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 27 And CompanyID = " & MyCompanyID
                        'End If


                        'Assign Values
                        _TableID = 0 'Customer
                        _TransType = 27 'Contra
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Contra-Entry"
                        JournNoGen = "CEntry"

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen



                        Me.dgridisReversed.Visible = False
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False


                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()
                        Me.SplitContainer1.Panel2Collapsed = False

                    Case 28 'BankingUndepositedFunds

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID


                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransType = 28 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 28 And CompanyID = " & MyCompanyID
                        ' End If
                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = False
                        Me.ExportButton.Visible = False
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                    Case 29 'Purchase Inquiry


                        Select Case CoProductID
                            Case 1
                                If RoleID = 1 Then Me.ConvertButton.Visible = True
                            Case 2
                                If LoginGroupID = 7 Then Me.ConvertButton.Visible = True 'Procure
                            Case 3
                                If RoleID = 1 Then Me.ConvertButton.Visible = True
                        End Select


                        MainMDI.StatusLabel.Text = "Purchase Inquiry ... "

                        Dim CurTitleNam As String = " Purchase Inquiry"
                        'Assign Values
                        _TableID = 2 'Supplier
                        _TransType = 29 'Purchase Inquiry
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Purchase Inquiry"
                        JournNoGen = "PI "

                        Me._jTableID = _TableID
                        Me._jTransType = _TransType
                        Me._jJCrDrID = _JCrDrID
                        Me._jJDCrDrID = _JDCrDrID
                        Me._jPosting = _Posting
                        Me._jClosedFY = _ClosedFY
                        Me.jJourn = Journ
                        Me.jJournNoGen = JournNoGen

                        Me.ReverseButton.Visible = False
                        Me.ViewButton.Visible = True
                        Me.ExportButton.Visible = True
                        Me.NotesReportsButton.Visible = False
                        Me.PrintButton.Visible = False

                        Call Filter()
                        Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And TableID = 2 And CompanyID = " & MyCompanyID

                        'If myUserID > 0 Then
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 29 And TableID = 2 And CompanyID = " & MyCompanyID & " And StaffID = " & myUserID
                        'Else
                        '    Me.JournalBindingSource.Filter = "Active = 1 And TransTypeID = 29 And TableID = 2 And CompanyID = " & MyCompanyID
                        'End If

                        Me.Text = " Purchase Orders"
                        Me.dgridJournalNo.HeaderText = "PO No"





                        Call Naming()
                        'Call FillUsers()
                        ' 'Call FillTransactionName()
                        Call CalculateTotals()

                        Me.SplitContainer1.Panel2Collapsed = False

                End Select

                Call Naming()
                'Call FillUsers()
                'Call FillTransactionName()
                Call CalculateTotals()
                Me.SplitContainer1.Panel2Collapsed = False

            ElseIf TransTypeID = 0 Then

                MainMDI.StatusLabel.Text = "All Transactions ... "

                Dim CurTitleNam As String = " All Transactions"
                Me.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

                Call Filter()
                Me.JournalBindingSource.Filter = mySrchStr & " And Active = 1 And CompanyID = " & MyCompanyID
                '   Me.JournalBindingSource.Filter = "Active = 1 And CompanyID = " & MyCompanyID

                Call Naming()
                ' 'Call FillUsers()
                'Call FillTransactionName()
                Call CalculateTotals()
                Call FillTransactionName()

                Me.Text = " All Transactions"
                Me.dgridJournalNo.HeaderText = "Transactions No"

                Me.dgridTotalAmt.HeaderText = "Total Amount"
                Me.dgridCredits.Visible = True
                Me.dgridCreditsBF.Visible = True

                Me.SplitContainer1.Panel2Collapsed = True

            End If

            'Added Comments/Review each transaction -Editable/Able for new on JournalDialog

            Me.AddButton.Visible = True
            Me.CloneButton.Visible = False

            Call LoadPayeeList(TransTypeID)

            Call GetSerialNo()
        End If

        'Me.CurrencyIDComboBox.SelectedIndex = -1
        'Me.CurrencyIDComboBox.Text = "-Filter Currency-"


    End Sub

    Private Sub PayMethodIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayMethodIDComboBox.SelectedIndexChanged

    End Sub

    Private Sub SendSMSButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SendSMSButton.Click

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
            Dim mTransTypeID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgvTransTypeID.DisplayIndex).Value
            'Call FillUsers()
            'Call FillTransactionName()
            If mTransTypeID = 8 Then
                Call SendAllSMSTwo(MyID)

            End If

        End If
    End Sub

    Sub SendAllSMSTwo(ByVal mJournalID As Integer)

        Dim con As New OleDbConnection(GetConString)
        con.Open()

        ' 1. Fetch all relevant records within date range
        Dim query As String = "SELECT JournalID, MemberName, Tel, Dated, ItemName, Amount, ItemCode, JournalNo FROM ActivityContributionsQuery WHERE JournalID = " & mJournalID & " ORDER BY JournalID"
        Dim cmd As New OleDbCommand(query, con)
        Dim reader As OleDbDataReader = cmd.ExecuteReader()

        ' 2. Dictionary to group by JournalID
        Dim journalData As New Dictionary(Of Integer, List(Of String))()
        Dim journalInfo As New Dictionary(Of Integer, Tuple(Of String, String, String))() ' JournalID -> (MemberName, Phone, Date)
        Dim Rcpt As String = ""

        While reader.Read()
            Dim journalID As Integer = reader("JournalID")
            Dim name As String = reader("MemberName").ToString()
            Dim phone As String = reader("Tel").ToString()
            Dim dated As String = CDate(reader("Dated")).ToString("dd-MM-yy")
            Dim item As String = ""
            item = reader("ItemCode").ToString()

            If item.Length = 0 Or item = "" Then
                item = reader("ItemName").ToString()

            End If

            Dim fullName As String = reader("MemberName").ToString().Trim()
            fullName = System.Text.RegularExpressions.Regex.Replace(fullName, "\s+", " ")

            Dim parts() As String = fullName.Split(" "c)

            Dim shortName As String = ""

            If parts.Length >= 2 Then
                shortName = parts(0) & " " & parts(1)
            ElseIf parts.Length = 1 Then
                shortName = parts(0)
            End If

            Rcpt = reader("JournalNo").ToString()
            Dim amount As String = FormatNumber(reader("Amount"), 0)

            ' Add each item contribution to the list
            If Not journalData.ContainsKey(journalID) Then
                journalData(journalID) = New List(Of String)()
                journalInfo(journalID) = Tuple.Create(name, phone, dated)
            End If

            journalData(journalID).Add(item & "-" & amount & "/=")
        End While
        reader.Close()

        Dim total As Integer = journalData.Count
        Dim counter As Integer = 0

        Dim smsForm As New frmSmsProgress()
        smsForm.progressBarSms.Maximum = total
        smsForm.Show()
        ' 3. Send SMS per JournalID
        For Each journalID As Integer In journalData.Keys

            counter += 1

            Dim contributions As List(Of String) = journalData(journalID)
            Dim info = journalInfo(journalID)
            Dim name As String = info.Item1
            Dim phone As String = info.Item2
            Dim dated As String = info.Item3
            'Dim Rcpt As String = info.Item7
            Rcpt = GetFieldVal("Journal", "JournalNo", "JournalID = " & journalID, "journalID > 0", )

            'Get field Val
            'name = "Edwin Moseti Ogaro"
            '  phone = "0728172134" ' <-- For testing: remove this in production
            ' Format phone number (remove leading 0, add +254)
            If phone.StartsWith("0") AndAlso phone.Length > 1 Then
                phone = "+254" & phone.Substring(1)
            ElseIf phone.StartsWith("254") Then
                phone = "+" & phone
            ElseIf Not phone.StartsWith("+254") Then
                phone = "+254" & phone ' For numbers without leading 0
            End If

            ' Build message
            '  Dim message As String = "Dear " & name & ", your contributions on " & dated & " for :" & vbCrLf
            Dim message As String = "Dear " & name
            message &= vbCrLf & "Your contributions on " & dated & " is received:" & vbCrLf
            message &= String.Join(vbCrLf, contributions) & vbCrLf
            message &= "RCPT No.:" & Rcpt
            message &= vbCrLf & "Thanks. TREASURY."
            message &= vbCrLf & vbCrLf & "Any Inquiries Contact - 0706 268876."


            ' 👉 Update popup form
            smsForm.UpdateProgress(phone, counter, total)

            ' Optional: Check length of message
            If phone.Length > 0 Then

                If message.Length <= 160 Then
                    SendSMSAndTrack(journalID, phone, message)
                Else
                    ' You can choose to send as is, split, or trim - for now we just send it
                    SendSMSAndTrack(journalID, phone, message)
                End If



            End If
        Next

        smsForm.Close()
        MsgBox("All SMS messages have been sent.", MsgBoxStyle.Information)

    End Sub

    Sub SendSMSAndTrack(ByVal journalID As Integer, ByVal phone As String, ByVal message As String)
        ' Example SMS sending function (replace this with your actual API call)
        ' Assuming SendSMS returns True if the SMS was successfully sent
        If SendSMS(phone, message) Then
            ' If SMS was sent successfully, insert the record into SMS_Sent table

            Dim NewCon As New OleDbConnection(GetConString)
            Try
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                ' Use parameterized query with proper date handling
                Dim insertSMS As New OleDbCommand("INSERT INTO SMS_Sent (JournalID, PhoneNumber, Message, DateSent, Status, IsFailed) VALUES (?, ?, ?, ?, ?, ?)", NewCon)

                ' Add parameters in EXACT same order as columns in SQL
                insertSMS.Parameters.AddWithValue("?", journalID)
                insertSMS.Parameters.AddWithValue("?", phone)
                insertSMS.Parameters.AddWithValue("?", message)

                ' Critical fix for MS Access dates:
                insertSMS.Parameters.Add("?", OleDbType.DBDate).Value = DateTime.Now ' Special handling for Access dates

                insertSMS.Parameters.AddWithValue("?", "Sent")
                insertSMS.Parameters.AddWithValue("?", False) ' False means not failed

                Dim Ks As Integer = insertSMS.ExecuteNonQuery()

                'Update Field Val of the Journal
                Dim kp As Integer = UpdateFieldVal("Journal", "JournalID", journalID, "isSent = " & True)

            Catch ex As Exception
                ' Always log errors
                MsgBox("Error saving SMS record: " & ex.Message, MsgBoxStyle.Critical)
                ' Consider rolling back any related transactions here
            Finally
                ' Ensure connection is closed even if error occurs
                If NewCon.State = ConnectionState.Open Then NewCon.Close()
            End Try
        Else
            Dim NewCon As New OleDbConnection(GetConString)
            Try
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                ' Use parameterized query with proper date handling
                Dim insertSMS As New OleDbCommand("INSERT INTO SMS_Sent (JournalID, PhoneNumber, Message, DateSent, Status, IsFailed) VALUES (?, ?, ?, ?, ?, ?)", NewCon)

                ' Add parameters in EXACT same order as columns in SQL
                insertSMS.Parameters.AddWithValue("?", journalID)
                insertSMS.Parameters.AddWithValue("?", phone)
                insertSMS.Parameters.AddWithValue("?", message)

                ' Critical fix for MS Access dates:
                insertSMS.Parameters.Add("?", OleDbType.DBDate).Value = DateTime.Now ' Special handling for Access dates

                insertSMS.Parameters.AddWithValue("?", "Failed")
                insertSMS.Parameters.AddWithValue("?", True) ' False means not failed

                Dim Ks As Integer = insertSMS.ExecuteNonQuery()

                'Update Field Val of the Journal
                Dim kp As Integer = UpdateFieldVal("Journal", "JournalID", journalID, "isSent = " & True)

            Catch ex As Exception
                ' Always log errors
                MsgBox("Error saving SMS record: " & ex.Message, MsgBoxStyle.Critical)
                ' Consider rolling back any related transactions here
            Finally
                ' Ensure connection is closed even if error occurs
                If NewCon.State = ConnectionState.Open Then NewCon.Close()
            End Try

        End If
    End Sub

    Public Function SendSMS(ByVal phoneNumber As String, ByVal message As String) As Boolean
        Try
            ' Force TLS 1.2 for security
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' TLS 1.2

            'Dim username As String = "EMBACENTSDA"
            'Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07"
            'Dim senderId As String = "EMBACENTSDA" ' Add your approved sender ID here


            Dim username As String = "EMBACENTSDA"
            Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07"
            Dim senderId As String = "EMBACENTSDA" ' Add your approved sender ID here

            Dim url As String = "https://api.africastalking.com/version1/messaging"

            ' Prepare POST data with senderId (added 'from' parameter)
            Dim postData As String = String.Format("username={0}&to={1}&message={2}&from={3}",
                                                 username,
                                                 phoneNumber,
                                                 Uri.EscapeDataString(message),
                                                 senderId)

            ' Create request
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "POST"
            request.Headers.Add("apiKey", apiKey)
            request.ContentType = "application/x-www-form-urlencoded"

            ' Write data
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)
            request.ContentLength = byteArray.Length

            Using stream As Stream = request.GetRequestStream()
                stream.Write(byteArray, 0, byteArray.Length)
            End Using


            ' Get response
            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim result As String = reader.ReadToEnd()

                    ' Check for XML response format
                    If result.Contains("<AfricasTalkingResponse>") Then
                        ' Check for success (look for "Sent to 1/1" in the message)
                        If result.Contains("<Message>Sent to 1/1") Then
                            Return True
                        ElseIf result.Contains("<status>UserInBlacklist</status>") Then
                            ' Check if this is a premium/shortcode number that can bypass restrictions
                            If phoneNumber.StartsWith("+2547") Or phoneNumber.StartsWith("+2541") Then ' Kenyan mobile number
                                ' Attempt to unblock via USSD (this may not work for all carriers)
                                Dim ussdCode As String = "*456*9#"
                                MsgBox("Number {phoneNumber} is blocked. Ask recipient to dial {ussdCode} to unblock promotional messages")

                                ' Optionally try resending as transactional SMS
                                ' You would need to check with Africa's Talking for proper implementation
                                ' Dim transactionalResult = SendTransactionalSMS(phoneNumber, message)
                            End If

                            ' Refund wallet since message wasn't delivered
                            '  RefundWalletDeduction(phoneNumber, message.Length) ' Implement this function

                            Return False
                        Else
                            ' Try to extract the error message from XML
                            Dim msgStart As Integer = result.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = result.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                Dim errorMsg As String = result.Substring(msgStart, msgEnd - msgStart)
                                MsgBox("SMS sending failed: " & errorMsg)
                            Else
                                MsgBox("SMS sending failed. Response: " & result)
                            End If
                            Return False
                        End If
                    Else
                        ' Handle non-XML responses
                        MsgBox("Unexpected response format: " & result)
                        Return False
                    End If
                End Using
            End Using


        Catch ex As WebException
            ' Handle web exceptions specifically
            If ex.Response IsNot Nothing Then
                Using stream As Stream = ex.Response.GetResponseStream()
                    Using reader As New StreamReader(stream)
                        Dim errorResponse As String = reader.ReadToEnd()
                        If errorResponse.Contains("<AfricasTalkingResponse>") Then
                            Dim msgStart As Integer = errorResponse.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = errorResponse.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                MsgBox("API Error: " & errorResponse.Substring(msgStart, msgEnd - msgStart))
                            Else
                                MsgBox("API Error: " & errorResponse)
                            End If
                        Else
                            MsgBox("API Error: " & errorResponse)
                        End If
                    End Using
                End Using
            Else
                MsgBox("Network Error: " & ex.Message)
            End If
            Return False

        Catch ex As Exception
            MsgBox("Error sending SMS: " & ex.Message)
            Return False
        End Try
    End Function

    Private Sub UpdateJournalsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateJournalsButton.Click
        Call UpdateJournalAndActPostingFromGrid()
        'Call UpdateJournalDatesByDateRange()
    End Sub


    Private Sub UpdateJournalAndActPostingFromGrid()
        Dim connectionString As String = GetConString()
        Dim successCount As Integer = 0

        Using connection As New OleDbConnection(connectionString)
            Try
                connection.Open()

                ' SQL with square brackets for potential reserved words
                Dim updateJournalSQL As String = "UPDATE [Journal] SET [CustMsg] = ?, [Memo] = ? WHERE [JournalID] = ?"
                Dim updateActPostingSQL As String = "UPDATE [ActPosting] SET [Description] = ? WHERE [JournalID] = ?"

                For Each row As DataGridViewRow In JournalDataGridView.Rows
                    If Not row.IsNewRow Then
                        Try
                            ' Safely get values with null checks
                            Dim journalID As Integer
                            Dim dMemo As String = String.Empty

                            ' Parse JournalID
                            If Not Integer.TryParse(row.Cells("dgridJournalID").Value.ToString(), journalID) Then
                                Continue For ' Skip invalid JournalIDs
                            End If

                            ' Get Memo text
                            If row.Cells("JournalDataGridMemo").Value IsNot Nothing Then
                                dMemo = row.Cells("JournalDataGridMemo").Value.ToString()
                            End If

                            ' Update Journal table (parameters in EXACT order as SQL)
                            Using journalCmd As New OleDbCommand(updateJournalSQL, connection)
                                journalCmd.Parameters.Add("@CustMsg", OleDbType.VarChar).Value = dMemo
                                journalCmd.Parameters.Add("@Memo", OleDbType.VarChar).Value = dMemo
                                journalCmd.Parameters.Add("@JournalID", OleDbType.Integer).Value = journalID
                                journalCmd.ExecuteNonQuery()
                            End Using

                            ' Update ActPosting table
                            Using actPostingCmd As New OleDbCommand(updateActPostingSQL, connection)
                                actPostingCmd.Parameters.Add("@Description", OleDbType.VarChar).Value = dMemo
                                actPostingCmd.Parameters.Add("@JournalID", OleDbType.Integer).Value = journalID
                                actPostingCmd.ExecuteNonQuery()
                            End Using

                            successCount += 1
                        Catch ex As Exception
                            ' Log row-specific errors but continue
                            Debug.WriteLine("Error updating JournalID {journalID}: {ex.Message}")
                        End Try
                    End If
                Next

                MessageBox.Show("Successfully updated {successCount} records", "Update Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub EditCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditCheckBox.CheckedChanged

    End Sub

    Private Sub UpdateJournalDatesByDateRange()
        Dim connectionString As String = GetConString()
        Dim journalIDs As New List(Of Integer)()
        Dim recordCount As Integer = 0
        Dim successCount As Integer = 0

        Using connection As New OleDbConnection(connectionString)
            Try
                connection.Open()

                ' Define the date range
                Dim startDate As DateTime = New DateTime(2025, 9, 28, 0, 0, 0)
                Dim endDate As DateTime = New DateTime(2025, 9, 28, 23, 59, 59)
                Dim newDate As DateTime = New DateTime(2025, 9, 27, 15, 0, 0)

                ' Collect JournalIDs where Date falls between the specified range
                Dim selectSQL As String = "SELECT JournalID FROM Journal WHERE [Dated] BETWEEN ? AND ?"

                Using selectCmd As New OleDbCommand(selectSQL, connection)
                    selectCmd.Parameters.Add("@StartDate", OleDbType.Date).Value = startDate
                    selectCmd.Parameters.Add("@EndDate", OleDbType.Date).Value = endDate

                    Using reader As OleDbDataReader = selectCmd.ExecuteReader()
                        While reader.Read()
                            journalIDs.Add(reader.GetInt32(0))
                            recordCount += 1
                        End While
                    End Using
                End Using

                ' Display record count
                MessageBox.Show("Found " & recordCount.ToString() & " records to update.", "Record Count", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Update tables if records were found
                If journalIDs.Count > 0 Then
                    ' Update Journal table
                    Dim updateJournalSQL As String = "UPDATE [Journal] SET [Dated] = ? WHERE [JournalID] = ?"

                    ' Update ActPosting table
                    Dim updateActPostingSQL As String = "UPDATE [ActPosting] SET [Dated] = ? WHERE [JournalID] = ?"

                    ' Update JournalBS table
                    '  Dim updateJournalBSSQL As String = "UPDATE [JournalBS] SET [Dated] = ? WHERE [JournalID] = ?"

                    ' Update JournalPL table (if needed)
                    ' Dim updateJournalPLSQL As String = "UPDATE [JournalPL] SET [Dated] = ? WHERE [JournalID] = ?"

                    ' Update each table for all collected JournalIDs
                    For Each journalID As Integer In journalIDs
                        Try
                            ' Update Journal table
                            Using journalCmd As New OleDbCommand(updateJournalSQL, connection)
                                journalCmd.Parameters.Add("@Dated", OleDbType.Date).Value = newDate
                                journalCmd.Parameters.Add("@JournalID", OleDbType.Integer).Value = journalID
                                journalCmd.ExecuteNonQuery()
                            End Using

                            ' Update ActPosting table
                            Using actPostingCmd As New OleDbCommand(updateActPostingSQL, connection)
                                actPostingCmd.Parameters.Add("@Dated", OleDbType.Date).Value = newDate
                                actPostingCmd.Parameters.Add("@JournalID", OleDbType.Integer).Value = journalID
                                actPostingCmd.ExecuteNonQuery()
                            End Using

                            ' Update JournalBS table
                            'Using journalBSCmd As New OleDbCommand(updateJournalBSSQL, connection)
                            '    journalBSCmd.Parameters.Add("@Dated", OleDbType.Date).Value = newDate
                            '    journalBSCmd.Parameters.Add("@JournalID", OleDbType.Integer).Value = journalID
                            '    journalBSCmd.ExecuteNonQuery()
                            'End Using

                            ' Update JournalPL table (if needed - uncomment if you have this table)
                            'Using journalPLCmd As New OleDbCommand(updateJournalPLSQL, connection)
                            '    journalPLCmd.Parameters.Add("@Date", OleDbType.Date).Value = newDate
                            '    journalPLCmd.Parameters.Add("@JournalID", OleDbType.Integer).Value = journalID
                            '    journalPLCmd.ExecuteNonQuery()
                            'End Using

                            successCount += 1

                        Catch ex As Exception
                            ' Log journalID-specific errors but continue
                            Debug.WriteLine("Error updating JournalID " & journalID.ToString() & ": " & ex.Message)
                        End Try
                    Next

                    MessageBox.Show("Successfully updated " & successCount.ToString() & " records", "Update Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("No records found for the specified date range.", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

            Catch ex As Exception
                MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        If FrmShown Then
            Dim ik As Integer = 0
            Dim rws As Integer = Me.JournalDataGridView.RowCount
            Dim JID As Integer = 0

            Do While ik < rws
                Dim MyID As Integer = Me.JournalDataGridView(Me.dgridJournalID.DisplayIndex, ik).Value

                Dim ks As Integer = UpdateFieldVal("Journal", "JournalID", MyID, "isSent = " & False)

                ik += 1
            Loop
        End If
    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label2.Click

    End Sub
End Class