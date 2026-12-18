
Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.IO

Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Text

Public Class JournalDialog

    Dim currClient As Integer = 0
    Dim IsAdvance As Boolean = False
    Dim f As New FillClass


    Dim ExpTab As Boolean = False
    Dim ItmTab As Boolean = False
    Dim RcvTab As Boolean = False

    Dim PayTab As Boolean = False
    Dim MkRfTab As Boolean = False
    Dim RcvRfTab As Boolean = False
    Dim CustSearchOrder As Integer = 0


#Region "Declaration"

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False

    Dim mytablename As String = ""
    Dim rcvDirectBill As Boolean = False
    Dim ItmTransType As Integer = 0

    Dim MyPaid As Boolean = False
    Dim MyPrevCredits As Double = 0.0


    'Credits From the Customer
    Dim WithCredits As Boolean = False
    Dim CreditsBF As Double = 0.0
    Dim CreditsUsed As Double = 0.0
    Dim CreditsBal As Double = 0.0

    Dim OverPayments As Double = 0.0
    Dim TotalAmtPaid As Double = 0.0
    Dim TotalAmtPayable As Double = 0.0
    Dim TotalUnUsedCredits As Double = 0.0

    Dim CurrSymbl As String = "Ksh "
    Dim ToInv As Boolean = False

    Dim NewAmtD As Double = 0.0
    Dim MyPOCredits As Double = 0.0

    Dim IsMemo As Boolean = False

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

    Public Property JournalID() As Integer
        Get
            Return _journalID
        End Get
        Set(ByVal value As Integer)
            _journalID = value
        End Set
    End Property

    Public Property ClientID() As Integer
        Get
            Return _clientID
        End Get
        Set(ByVal value As Integer)
            _clientID = value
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


    Public Property TransAccount() As Integer
        Get
            Return _TransAct
        End Get
        Set(ByVal value As Integer)
            _TransAct = value
        End Set
    End Property

    Public Property Supplier() As Integer
        Get
            Return _Supplier
        End Get
        Set(ByVal value As Integer)
            _Supplier = value
        End Set
    End Property

    Public Property Customer() As Integer
        Get
            Return _Customer
        End Get
        Set(ByVal value As Integer)
            _Customer = value
        End Set
    End Property

    Public Property ClassofTrans() As Integer
        Get
            Return _ClassofTrans
        End Get
        Set(ByVal value As Integer)
            _ClassofTrans = value
        End Set
    End Property

    Public Property DepositTo() As Integer
        Get
            Return _DepositTo
        End Get
        Set(ByVal value As Integer)
            _DepositTo = value
        End Set
    End Property

    Public Property PymtMtd() As Integer
        Get
            Return _PymtID
        End Get
        Set(ByVal value As Integer)
            _PymtID = value
        End Set
    End Property

    Public Property Payee() As Integer
        Get
            Return _PayeeID
        End Get
        Set(ByVal value As Integer)
            _PayeeID = value
        End Set
    End Property



    Dim _ClntIDj As Integer
    Public Property _ClntID() As Integer
        Get
            Return _ClntIDj
        End Get
        Set(ByVal value As Integer)
            _ClntIDj = value
        End Set
    End Property

    Dim _ActIDj As Integer
    Public Property _ActID() As Integer
        Get
            Return _ActIDj
        End Get
        Set(ByVal value As Integer)
            _ActIDj = value
        End Set
    End Property

    Dim _OperationIDj As Integer
    Public Property _OperationID() As Integer
        Get
            Return _OperationIDj
        End Get
        Set(ByVal value As Integer)
            _OperationIDj = value
        End Set
    End Property

    Dim _TableIDj As Integer
    Public Property _TableID() As Integer
        Get
            Return _TableIDj
        End Get
        Set(ByVal value As Integer)
            _TableIDj = value
        End Set
    End Property

    Dim _TransTypej As Integer
    Public Property _TransType() As Integer
        Get
            Return _TransTypej
        End Get
        Set(ByVal value As Integer)
            _TransTypej = value
        End Set
    End Property

    Dim _JCrDrIDj As Integer
    Public Property _JCrDrID() As Integer
        Get
            Return _JCrDrIDj
        End Get
        Set(ByVal value As Integer)
            _JCrDrIDj = value
        End Set
    End Property

    Dim _JDCrDrIDj As Integer
    Public Property _JDCrDrID() As Integer
        Get
            Return _JDCrDrIDj
        End Get
        Set(ByVal value As Integer)
            _JDCrDrIDj = value
        End Set
    End Property

    Dim _Postingj As Boolean
    Public Property _Posting() As Boolean
        Get
            Return _Postingj
        End Get
        Set(ByVal value As Boolean)
            _Postingj = value
        End Set
    End Property

    Dim _ClosedFYj As Boolean
    Public Property _ClosedFY() As Boolean
        Get
            Return _ClosedFYj
        End Get
        Set(ByVal value As Boolean)
            _ClosedFYj = value
        End Set
    End Property

    Dim Journj As String
    Public Property Journ() As String
        Get
            Return Journj
        End Get
        Set(ByVal value As String)
            Journj = value
        End Set
    End Property

    Dim JournNoGenj As String
    Public Property JournNoGen() As String
        Get
            Return JournNoGenj
        End Get
        Set(ByVal value As String)
            JournNoGenj = value
        End Set
    End Property

#End Region

#Region "Form Load"

    Private Sub GridStyles()

        DialogJournalBSDataGridView.EnableHeadersVisualStyles = False
        DialogJournalBSDataGridView.ColumnHeadersHeight = 25
        ' Set the header height

        ' Customize the header style
        With DialogJournalBSDataGridView.ColumnHeadersDefaultCellStyle
            .BackColor = Color.MediumSeaGreen
            .ForeColor = Color.White  ' Optional: To ensure text is readable
            .Font = New Font("Segoe UI", 10, FontStyle.Bold) ' Optional: Adjust font style
            .Alignment = DataGridViewContentAlignment.MiddleLeft ' Center-align header text
        End With
        ' Set the style for the grid contents
        With DialogJournalBSDataGridView.DefaultCellStyle
            .Font = New Font("Segoe UI", 8, FontStyle.Regular) ' Font size and style
            .ForeColor = Color.Black   ' Cell text color
            .BackColor = Color.White       ' Optional: Ensure background color is set if needed
        End With

        DialogJournalRecvPymtDataGridView.EnableHeadersVisualStyles = False
        DialogJournalRecvPymtDataGridView.ColumnHeadersHeight = 30
        ' Set the header height

        ' Customize the header style
        With DialogJournalRecvPymtDataGridView.ColumnHeadersDefaultCellStyle
            .BackColor = Color.MediumSeaGreen
            .ForeColor = Color.White  ' Optional: To ensure text is readable
            .Font = New Font("Segoe UI", 10, FontStyle.Bold) ' Optional: Adjust font style
            .Alignment = DataGridViewContentAlignment.MiddleLeft ' Center-align header text
        End With
        ' Set the style for the grid contents
        With DialogJournalRecvPymtDataGridView.DefaultCellStyle
            .Font = New Font("Segoe UI", 8, FontStyle.Bold) ' Font size and style
            .ForeColor = Color.Black   ' Cell text color
            .BackColor = Color.White       ' Optional: Ensure background color is set if needed
        End With

        DialogJournalRecvPymtDataGridView.RowTemplate.Height = 25
        DialogJournalBSDataGridView.RowTemplate.Height = 25


    End Sub

    Dim isThermal As Boolean = False

    Private Sub LoadItemsForSearch()
        Try
            Using conn As New OleDbConnection(GetConString())
                conn.Open()

                Dim query As String = "SELECT ItemID, ItemName FROM Items ORDER BY ItemID ASC"
                Dim cmd As New OleDbCommand(query, conn)
                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                ' Bind to ComboBox column
                Dim itemIDColumn As DataGridViewComboBoxColumn = CType(DialogJournalBSDataGridView.Columns("DialogJournalBSDataGridItemID"), DataGridViewComboBoxColumn)

                If itemIDColumn IsNot Nothing Then
                    itemIDColumn.DataSource = dt
                    itemIDColumn.DisplayMember = "ItemName"
                    itemIDColumn.ValueMember = "ItemID"
                    itemIDColumn.AutoComplete = True
                End If

            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading items: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub JournalDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'MyDataSet.OtherFamilyMembers' table. You can move, or remove it, as needed.
        Me.OtherFamilyMembersTableAdapter.Fill(Me.MyDataSet.OtherFamilyMembers)

        Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)
        MainMDI.StatusLabel.Text = "Please wait for the form to load..."
        Cursor = Cursors.WaitCursor
        Me.Hide()
        '   Me.DialogJournalBSItemsBindingSource.Sort = "ItemTypeID ASC, ItemID ASC"
        If LoginGroupID = 3 Or LoginGroupID = 5 Then Me.DialogJournalBSItemsBindingSource.Sort = "ItemID ASC" Else Me.DialogJournalBSItemsBindingSource.Sort = "ItemID ASC"

        Call GridStyles()
        ' Make sure ItemsBindingSource is properly set up
       
        ' Also, you can pre-load items into a collection for faster searching
        LoadItemsForSearch()
    End Sub

    Private Sub JournalDialog_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated

    End Sub

    Private Sub JournalDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        DialogJournalBSDataGridView.ContextMenuStrip = Me.BSContextMenuStrip

        FrmShown = False

        Me.AmtDueTextBox.Location = New Point(102, 11)
        Call IndexAssignment()

        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)

        Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
        Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
        Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)

        ' Me.DialogJournalBSItemsBindingSource.Sort = "ItemTypeID ASC, ItemID ASC"
        If LoginGroupID = 3 Or LoginGroupID = 5 Then Me.DialogJournalBSItemsBindingSource.Sort = "ItemID ASC" Else Me.DialogJournalBSItemsBindingSource.Sort = "ItemID ASC"

        'Set the IDs for Cheque
        If _TransType = 21 And _journalID > 0 Then
            Me.Payee = chPayeeID
        Else
            Me.Payee = 0
        End If

        If _journalID > 0 Then

            Me.DialogJournalPLBindingsource.DataSource = myGetData("SELECT * FROM JournalPL WHERE JournalID = " & _journalID)
            Me.DialogJournalBSBindingsource.DataSource = myGetData("SELECT * FROM JournalBS WHERE JournalID = " & _journalID)
            Me.DialogJournalBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE JournalID = " & _journalID)

            Me.DialogJournalBindingSource.Filter = "JournalID = " & _journalID
            Me.DialogJournalPLBindingsource.Filter = "JournalID = " & _journalID
            Me.DialogJournalBSBindingsource.Filter = "JournalID = " & _journalID
            Me.DialogJournalBindingSource.ResetBindings(True)

            Dim ActID As Integer = Me.AccountIDComboBox.SelectedValue
            Dim CustomerID As Integer = Me.CustomerIDComboBox.SelectedValue
            Dim SupplierID As Integer = Me.SupplierIDComboBox.SelectedValue
            Call JournalDialogLoad()
            Me.AccountIDComboBox.SelectedValue = ActID
            Call ClientLoad()

            Me.CustomerIDComboBox.SelectedValue = CustomerID
            Me.SupplierIDComboBox.SelectedValue = SupplierID

        Else

            Me.DialogJournalBindingSource.Filter = "JournalID = " & _journalID.ToString()
            Me.DialogJournalPLBindingsource.Filter = "JournalID = " & _journalID.ToString()
            Me.DialogJournalBSBindingsource.Filter = "JournalID = " & _journalID.ToString()

            Me.TotalAmtTextBox.Text = 0

            'Filter 
            If _TransType = 3 Or _TransType = 5 Or _TransType = 22 Or _TransType = 23 Then
                Me.DialogJournalBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE JournalID = " & _journalID)
            End If

            Call JournalDialogLoad()

        End If

        Dim frmText As String = "Ready"

        MainMDI.StatusLabel.Text = "Ready"
        Me.Show()
        MainMDI.StatusLabel.Text = frmText
        Cursor = Cursors.Default

        Me.DialogJournalPLDataGridJournalPLID.Visible = False
        Me.DialogJournalBSDataGridJournalBSID.Visible = False
        Me.DialogJournalPayBillDataGridJournalID.Visible = False
        Me.DialogJournalRecvPymtDataGridJournalID.Visible = False
        Me.MakeRefundDataGridJournalID.Visible = False
        Me.ReceiveRefundDataGridJournalID.Visible = False

        Call ProcedureGroup()

        If _journalID = 0 Then
            If _ClntID > 0 Then
                If Me.CustomerIDComboBox.Visible = True Then
                    TransAccount = _ActID
                    Customer = _ClntID
                ElseIf Me.SupplierIDComboBox.Visible = True Then
                    TransAccount = _ActID
                    Supplier = _ClntID
                End If
            Else
                Me.AccountIDComboBox.SelectedIndex = -1
            End If
        End If

        If Me.PymtMethodIDComboBox.Visible = True And Me.PymtMethodIDComboBox.SelectedIndex = 1 Then
            Me.DialogJournalChequeNoTextBox.Visible = True
            Me.DialogJournalChequeNoLabel.Visible = True
        Else
            Me.DialogJournalChequeNoTextBox.Visible = False
            Me.DialogJournalChequeNoLabel.Visible = False
            Me.DialogJournalChequeNoLabel.ForeColor = Color.Black
        End If

        '2: PO; 4: Bill
        If _TransType = 2 Or _TransType = 4 Then
            ' Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID = 2" ' or SubContracted = 1"
        End If

        If _TransType = 13 Or _TransType = 24 Then
            Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID = 2 or ItemTypeID = 3"
            Me.DialogJournalBSDataGridRate.Visible = False
            Me.DialogJournalBSDataGridAmount.Visible = False
            Me.DialogJournalBSDataGridTaxID.Visible = False
            Me.DialogJournalBSDataGridTaxAmt.Visible = False
            Me.DialogJournalBSDataGridItemID.Width = 200
            Me.DialogJournalBSDataGridQuan.Width = 100
            Me.DialogJournalBSDataGridDescription.Width = 250
            Me.DialogJournalDeliveredCheckBox.Checked = True
            Me.DialogJournalDeliveredCheckBox.Visible = False
            FormatMe(Me.TotalAmtTextBox)
            Me.TotalAmtTextBox.Visible = False
            Me.DialogJournalTotalAmtLabel.Visible = False
        End If

        'Setup size
        Me.Size = New Size(900, 650)
        Me.Dock = DockStyle.Fill

        FormatMe(TotalAmtTextBox)
        Dim MyActID As Integer = 0

        'Call load list procedures
        Call LoadAccountsList()
        Call LoadSupplierList()
        Call LoadCustomerList()

        Call LoadClassList()
        Call LoadDepositToList()
        Call LoadPymtMethodList()

        Select Case _TransType
            Case 1, 2, 4, 6, 21
                Me.MemoriseToolStripMenuItem.Visible = True
            Case Else
                Me.MemoriseToolStripMenuItem.Visible = False
        End Select

        frmLoaded = True

        If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
        And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then

            'Call procedures
            Call ExpCalculate()
            Call ItemCalculate()
            Call BSTotal()
            Call PLTotal()

            TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
            Me.TotalAmtTextBox.Text = TotalAmt

            Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
            Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

            FormatMe(Me.TotalAmtTextBox)
            Call FormatItemsTab(ItmsTab)
            Call FormatExpTab(ExpTab)

        End If

        Call FormatMe(Me.SourceActBalTextBox)
        Call FormatMe(Me.DestinyActTextBox)
        Call FormatMe(TotalAmtTextBox)

        If _journalID > 0 Then
            If _TransType = 4 Then
                Me.DialogJournalSaveCloseButton.Enabled = False
                Me.DialogJournalSaveNewButton.Enabled = False
                Me.UnusedCreditsTextBox.Visible = False
                Me.UnusedCreditsLabel.Visible = False
                MainMDI.StatusLabel.Text = "Existing bills does not allow changes!"

                _Posting = BillPosted
            End If
            If _TransType = 2 And Me.DialogJournalBillRecdCheckBox.Checked = True Then
                Me.DialogJournalEstimateToInvoiceButton.Visible = False
                Me.DialogJournalEstimateToInvoiceButton.Enabled = False
                Me.DialogJournalSaveCloseButton.Enabled = False
                Me.DialogJournalSaveNewButton.Enabled = False
                MainMDI.StatusLabel.Text = "The Changes will not be effected because this PO is already Billed!"
            End If
            If _TransType = 6 And Me.DialogJournalBillRecdCheckBox.Checked = True Then
                Me.DialogJournalSaveCloseButton.Enabled = False
                Me.DialogJournalSaveNewButton.Enabled = False
                MainMDI.StatusLabel.Text = "The Changes will not be effected because this Item Receipt is already Billed!"
            End If
            If _TransType = 2 Or _TransType = 6 AndAlso Me.CloneCheckBox.Checked = False Then
                Dim ChkQuans As Integer = 0
                Dim Quan As Integer = 0
                Dim stkBal As Integer = 0
                If con.State = ConnectionState.Closed Then con.Open()
                Dim dr As OleDbDataReader
                Dim MyRw As New OleDbCommand
                Dim Str As String = "SELECT Quantity, StockBal FROM Stock WHERE JournalID = " & _journalID
                MyRw.CommandText = Str
                MyRw.Connection = con
                dr = MyRw.ExecuteReader()
                Do While dr.Read()
                    Quan = 0
                    stkBal = 0
                    If Not dr("Quantity") Is DBNull.Value Then Quan = dr("Quantity")
                    If Not dr("StockBal") Is DBNull.Value Then stkBal = dr("StockBal")
                    If Quan <> stkBal Then
                        ChkQuans += 1
                    End If
                Loop
                If con.State = ConnectionState.Open Then con.Close()
                If ChkQuans > 0 Then
                    MainMDI.StatusLabel.Text = "The Changes will not be effected!"
                    Me.DialogJournalSaveCloseButton.Enabled = False
                    Me.DialogJournalSaveNewButton.Enabled = False
                End If
            End If

            If _TransType = 11 Or _TransType = 12 Then

                Dim refunded As Boolean = False
                If con.State = ConnectionState.Closed Then con.Open()
                Dim dr As OleDbDataReader
                Dim MyRw As New OleDbCommand
                Dim Str As String = "SELECT Refunded FROM Journal WHERE JournalID = " & _journalID
                MyRw.CommandText = Str
                MyRw.Connection = con
                dr = MyRw.ExecuteReader()
                Do While dr.Read()
                    If Not dr("Refunded") Is DBNull.Value Then refunded = dr("Refunded")
                    Exit Do
                Loop

                If refunded = True Then
                    Me.DialogJournalSaveCloseButton.Enabled = False
                    Me.DialogJournalSaveNewButton.Enabled = False
                    If _TransType = 11 Then
                        MainMDI.StatusLabel.Text = "The Changes will not be effected because this Cr Memo is already Refunded!"
                    Else
                        MainMDI.StatusLabel.Text = "The Changes will not be effected because this Dr Memo is already Refunded!"
                    End If
                End If
                If con.State = ConnectionState.Open Then con.Close()
            End If

            If _TransType = 7 Or _TransType = 20 Then

                Dim Converted As Boolean = False
                If con.State = ConnectionState.Closed Then con.Open()
                Dim dr As OleDbDataReader
                Dim MyRw As New OleDbCommand
                Dim Str As String = "SELECT Converted FROM Journal WHERE JournalID = " & _journalID
                MyRw.CommandText = Str
                MyRw.Connection = con
                dr = MyRw.ExecuteReader()
                Do While dr.Read()
                    If Not dr("Converted") Is DBNull.Value Then Converted = dr("Converted")
                    Exit Do
                Loop

                If Converted = True Then
                    Me.DialogJournalEstimateToInvoiceButton.Enabled = False
                    Me.DialogJournalEstimateToInvoiceButton.Visible = False
                End If
                If con.State = ConnectionState.Open Then con.Close()

            End If

        End If

        If Me.DialogJournalBillRecdCheckBox.Checked = True Then
            Me.DialogJournalBillRecdCheckBox.Enabled = False
        Else
            Me.DialogJournalBillRecdCheckBox.Enabled = True
        End If

        If Me.DialogJournalDeliveredCheckBox.Checked = True Then
            Me.DialogJournalDeliveredCheckBox.Enabled = False
        Else
            Me.DialogJournalDeliveredCheckBox.Enabled = True
        End If

        If _journalID = 0 And _TransType = 5 Or _TransType = 23 Then
            Me.GroupWithUndepositedRadioButton.Checked = True
            Me.DepositedToComboBox.Text = ""
        End If

        FormatMe(Me.ExchangeRateTextBox)

        'Check Whether the Record is Active 
        If _journalID > 0 Then

            If Me.ActiveCheckBox.Checked = False Then
                Me.DialogJournalSaveCloseButton.Enabled = False
                Me.DialogJournalSaveNewButton.Enabled = False
                Me.DialogJournalResetButton.Enabled = False
                MainMDI.StatusLabel.Text = "This Record is disabled!"
            End If

        End If
        If _TransType = 4 Then
            Me.DialogJournalBillRecdCheckBox.Visible = False
            Me.DialogJournalBillRecdLabel.Visible = False
        End If

        If _journalID = 0 And _TransType = 1 Or _TransType = 4 Then

            Me.UnusedCreditsTextBox.Visible = True
            Me.UnusedCreditsLabel.Visible = True
            FormatMe(Me.UnusedCreditsTextBox)

        End If

        Select Case _TransType

            Case 3, 5

                Me.UnusedCreditsLabel.Visible = True
                Me.UnusedCreditsTextBox.Visible = True

                Me.NewCreditsLabel.Visible = True
                Me.NewCreditsTextBox.Visible = True

                Me.TotalAmtDueLabel.Visible = True
                Me.TotalAmtDueTextBox.Visible = True

                Me.TotalAmtTextBox.ReadOnly = False
                Me.TotalAmtTextBox.BackColor = Color.Silver
                Me.DialogJournalTotalAmtLabel.Text = "Amt Received:"

            Case 22, 23

                Me.TotalAmtDueLabel.Visible = True
                Me.TotalAmtDueTextBox.Visible = True

                Me.TotalAmtTextBox.ReadOnly = True
                Me.TotalAmtTextBox.BackColor = Color.Silver
        End Select

        FormatMe(Me.TotalAmtTextBox)
        FormatMe(Me.UnusedCreditsTextBox)
        FormatMe(Me.NewCreditsTextBox)
        FormatMe(Me.TotalAmtDueTextBox)


        'Call dAddhandlers()

        If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
        And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then

            'Call procedures
            Call ExpCalculate()
            Call ItemCalculate()
            Call BSTotal()
            Call PLTotal()

            TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
            Me.TotalAmtTextBox.Text = TotalAmt

            Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
            Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

            FormatMe(Me.TotalAmtTextBox)
            Call FormatItemsTab(ItmsTab)
            Call FormatExpTab(ExpTab)

        End If

        Call FormatMe(Me.SourceActBalTextBox)
        Call FormatMe(Me.DestinyActTextBox)
        Call FormatMe(Me.TotalAmtTextBox)

        'Check Whether the Record is Active 
        If _journalID > 0 Then

            If Me.ActiveCheckBox.Checked = False Then
                Me.DialogJournalSaveCloseButton.Enabled = False
                Me.DialogJournalSaveNewButton.Enabled = False
                Me.DialogJournalResetButton.Enabled = False
                MainMDI.StatusLabel.Text = "This Record is disabled!"
            End If
            If _TransType = 1 Or _TransType = 4 Then
                If Me.DialogJournalPaidCheckBox.Checked = True Then
                    Me.PaidRichTextBox.Visible = True
                End If
            End If
        End If

        If _journalID = 0 And _TransType = 5 Or _TransType = 23 Then
            Me.DepositedToRadioButton.Checked = True
            Me.DepositedToComboBox.Text = "-Select Account-"
        End If

        If _journalID = 0 Or Me.CloneCheckBox.Checked = True Then
            DialogJournalDeliveredCheckBox.Checked = True
        End If

        Select Case _TransType
            Case 3
                Call ChkBillPymtValues()
                Call GetTotalPayments()
            Case 5
                Call ChkRcvPymtValues()
                Call GetTotalPayments()
            Case 22 'make Payment
                Call ChkMakeRefValues()
                Call GetTotalPayments()
            Case 23 'Receive payment
                Call ChkRcvRefValues()
                Call GetTotalPayments()
        End Select

        frmLoaded = True
        FrmShown = True

        If _TransType = 1 Or _TransType = 4 Then
            If _journalID > 0 And Not Me.CloneCheckBox.Checked Then
                Me.AmtDueLabel.Visible = True
                Me.AmtDueTextBox.Visible = True
                FormatMe(Me.AmtDueTextBox)
            End If
        End If

        FormatMe(Me.TotalAmtTextBox)

        If _journalID = 0 Or Me.CloneCheckBox.Checked Then
            Me.PLActivityBindingSource.Filter = "Closed = False"
            Me.BSActivityBindingSource.Filter = "Closed = False"
        End If
        Call GetItemCodes()

        If _TransType = 6 Or _TransType = 5 Or _TransType = 3 Then
            Me.InKindCheckBox.Location = New Point(283, 122)
            Me.InKindCheckBox.Visible = True

            Me.InKindReceiveSplitContainer.SplitterDistance = 0
            Me.InKindPayBillSplitContainer.SplitterDistance = 0

            If Me.InKindCheckBox.Checked Then
                Me.DialogJournalBillRecdLabel.Visible = False
                Me.DialogJournalBillRecdCheckBox.Visible = False
                Me.DialogJournalBillRecdCheckBox.Checked = False
            End If
        End If

        Select Case _TransType
            Case 1
                Me.DialogJournalMemoTextBox.Text = "Members Pledges Entry"

            Case 8
                ' Me.DialogJournalMemoTextBox.Text = "Direct Sales Created on " & Date.Today
                Me.DialogJournalMemoTextBox.Text = "Tithes & Offerings"

            Case 11
                Me.DialogJournalMemoTextBox.Text = "Contribution Reimbursement"

            Case 22
                Me.DialogJournalMemoTextBox.Text = "Refunds Made Trans"
            Case 5
                Me.DialogJournalMemoTextBox.Text = "Member Pledges Payment"

            Case Else

                Me.DialogJournalMemoTextBox.Text = "Transaction Entry"

        End Select

    End Sub

    Private Sub JournalDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub JournalDialog_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

    End Sub
    Private Sub JournalDialog_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        FrmClosing = True

        If con.State = ConnectionState.Open Then con.Close()

        For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
            If ChildForm.Name = "JournalList" Then
                ChildForm.BringToFront()
                ChildForm.WindowState = FormWindowState.Minimized
                ChildForm.WindowState = FormWindowState.Maximized
                Exit Sub
                Exit For
            End If
        Next

    End Sub

    Private Sub GetItemCodes()

        Dim i As Integer = 0
        Dim rws As Integer = 0
        Dim myCode As String = ""
        Dim MyID As Integer = 0

        Select Case _TransType

            Case 1, 2, 4, 6, 7, 8, 11, 12, 14, 20, 21

                If Me.DialogJournalBSDataGridView.AllowUserToAddRows Then
                    rws = Me.DialogJournalBSDataGridView.RowCount - 1
                Else
                    rws = Me.DialogJournalBSDataGridView.RowCount
                End If

                If con.State = ConnectionState.Closed Then con.Open() 'Open connection

                Do While i < rws

                    myCode = 0
                    MyID = 0

                    Dim ItmCodeIndex As Integer = Me.JournalBSDataGridItemCode.DisplayIndex
                    Dim ItmIDIndex As Integer = Me.DialogJournalBSDataGridItemID.DisplayIndex

                    If Me.DialogJournalBSDataGridView(ItmIDIndex, i).Value Is DBNull.Value Then
                        Me.DialogJournalBSDataGridView(ItmIDIndex, i).Value = 0
                    End If
                    If Me.DialogJournalBSDataGridView(ItmIDIndex, i).Value Is Nothing Then
                        Me.DialogJournalBSDataGridView(ItmIDIndex, i).Value = 0
                    End If

                    MyID = Me.DialogJournalBSDataGridView(ItmIDIndex, i).Value

                    Dim dr As OleDbDataReader
                    Dim selItems As New OleDbCommand("SELECT ItemCode FROM Items WHERE ItemID = " & MyID, con)
                    dr = selItems.ExecuteReader()
                    Do While dr.Read()

                        If dr("ItemCode") IsNot DBNull.Value Then myCode = dr("ItemCode")
                        Me.DialogJournalBSDataGridView(ItmCodeIndex, i).Value = myCode
                        Exit Do
                    Loop
                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                    i += 1

                Loop
                If con.State = ConnectionState.Open Then con.Close()

        End Select
    End Sub

    Private Sub IndexAssignment()

        'PL
        PLdJPLID = Me.DialogJournalPLDataGridJournalPLID.DisplayIndex
        PLdJID = Me.DialogJournalPLDataGridJournalID.DisplayIndex
        PLdDesc = Me.DialogJournalPLDataGridDescription.DisplayIndex
        PLdAct = Me.DialogJournalPLDataGridAccountID.DisplayIndex
        PLdAmt = Me.DialogJournalPLDataGridAmount.DisplayIndex
        PLdTax = Me.DialogJournalPLDataGridTaxID.DisplayIndex
        PLdTAmt = Me.DialogJournalPLDataGridTaxAmt.DisplayIndex
        PLdDrCr = Me.DialogJournalPLDataGridDrCrID.DisplayIndex
        PLdRecon = Me.DialogJournalPLDataGridReconciled.DisplayIndex
        PLdLUpdated = Me.DialogJournalPLDataGridLastUpdated.DisplayIndex

        'BS
        BSdJBSID = Me.DialogJournalBSDataGridJournalBSID.DisplayIndex
        BSdJID = Me.DialogJournalBSDataGridJournalID.DisplayIndex
        BSdDesc = Me.DialogJournalBSDataGridDescription.DisplayIndex
        BSdItem = Me.DialogJournalBSDataGridItemID.DisplayIndex
        BSdQuan = Me.DialogJournalBSDataGridQuan.DisplayIndex
        BSdRate = Me.DialogJournalBSDataGridRate.DisplayIndex
        BSdAmt = Me.DialogJournalBSDataGridAmount.DisplayIndex
        BSdTax = Me.DialogJournalBSDataGridTaxID.DisplayIndex
        BSdTAmt = Me.DialogJournalBSDataGridTaxAmt.DisplayIndex
        BSdAct = Me.DialogJournalBSDataGridAccountID.DisplayIndex
        BSdDrCr = Me.DialogJournalBSDataGridDrCrID.DisplayIndex
        BSdRecon = Me.DialogJournalBSDataGridReconciled.DisplayIndex
        BSdLUpdated = Me.DialogJournalBSDataGridLastUpdated.DisplayIndex

        'Receive Payment
        RcvPymtJID = Me.DialogJournalRecvPymtDataGridJournalID.DisplayIndex
        RcvPymtAppTo = Me.DialogJournalRecvPymtDataGridAppliedTo.DisplayIndex
        RcvPymtDated = Me.DialogJournalRecvPymtDataGridDated.DisplayIndex
        RcvPymtDesc = Me.DialogJournalRecvPymtDataGridMemo.DisplayIndex
        RcvPymtJNo = Me.DialogJournalRecvPymtDataGridJournalNo.DisplayIndex
        RcvPymtTotalAmt = Me.DialogJournalRecvPymtDataGridTotalAmt.DisplayIndex
        RcvPymtAmtDue = Me.DialogJournalRecvPymtDataGridAmtDue.DisplayIndex
        RcvPymtCredits = Me.DialogJournalRecvPymtDataGridCredits.DisplayIndex
        RcvPymtPayment = Me.DialogJournalRecvPymtDataGridPayment.DisplayIndex
        RcvPymtAmtPaid = Me.DialogJournalRecvPymtDataGridAmountPaid.DisplayIndex
        RcvPymtPaid = Me.DialogJournalRecvPymtDataGridPaid.DisplayIndex
        RcvPymtLUpdated = Me.DialogJournalRecvPymtDataGridLastUpdated.DisplayIndex

        'Pay Bill
        PayBillJID = Me.DialogJournalPayBillDataGridJournalID.DisplayIndex
        PayBillAppTo = Me.DialogJournalPayBillDataGridAppliedTo.DisplayIndex
        PayBillDesc = Me.DialogJournalPayBillDataGridMemo.DisplayIndex
        PayBillDateDue = Me.DialogJournalPayBillDataGridDateDue.DisplayIndex
        PayBillSupplier = Me.DialogJournalPayBillDataGridProviderID.DisplayIndex
        PayBillJNo = Me.DialogJournalPayBillDataGridJournalNo.DisplayIndex
        PayBillTotalAmt = Me.DialogJournalPayBillDataGridTotalAmt.DisplayIndex
        PayBillAmtDue = Me.DialogJournalPayBillDataGridAmtDue.DisplayIndex
        PayBillCredits = Me.DialogJournalPayBillDataGridCredits.DisplayIndex
        PayBillPayment = Me.DialogJournalPayBillDataGridPayment.DisplayIndex
        PayBillAmtPaid = Me.DialogJournalPayBillDataGridAmountPaid.DisplayIndex
        PayBillPaid = Me.DialogJournalPayBillDataGridPaid.DisplayIndex
        PayBillLUpdated = Me.DialogJournalPayBillDataGridLastUpdated.DisplayIndex

        'Make Refund
        MakeRefJID = Me.MakeRefundDataGridJournalID.DisplayIndex
        MakeRefAppTo = Me.MakeRefundDataGridAppliedTo.DisplayIndex
        MakeRefDesc = Me.MakeRefundDataGridMemo.DisplayIndex
        MakeRefDated = Me.MakeRefundDataGridDated.DisplayIndex
        MakeRefJNo = Me.MakeRefundDataGridJournalNo.DisplayIndex
        MakeRefTotalAmt = Me.MakeRefundDataGridTotalAmt.DisplayIndex
        MakeRefAmtDue = Me.MakeRefundDataGridAmtDue.DisplayIndex
        MakeRefCredits = Me.MakeRefundDataGridCredits.DisplayIndex
        MakeRefPayment = Me.MakeRefundDataGridPayment.DisplayIndex
        MakeRefAmtPaid = Me.MakeRefundDataGridAmountPaid.DisplayIndex
        MakeRefPaid = Me.MakeRefundDataGridPaid.DisplayIndex
        MakeRefLUpdated = Me.MakeRefundDataGridLastUpdated.DisplayIndex

        'Receive Refund
        RcvRefJID = Me.ReceiveRefundDataGridJournalID.DisplayIndex
        RcvRefDesc = Me.ReceiveRefundDataGridMemo.DisplayIndex
        RcvRefAppTo = Me.ReceiveRefundDataGridAppliedTo.DisplayIndex
        RcvRefDated = Me.ReceiveRefundDataGridDated.DisplayIndex
        RcvRefJNo = Me.ReceiveRefundDataGridJournalNo.DisplayIndex
        RcvRefTotalAmt = Me.ReceiveRefundDataGridTotalAmt.DisplayIndex
        RcvRefAmtDue = Me.ReceiveRefundDataGridAmtDue.DisplayIndex
        RcvRefCredits = Me.ReceiveRefundDataGridCredits.DisplayIndex
        RcvRefPayment = Me.ReceiveRefundDataGridPayment.DisplayIndex
        RcvRefAmtPaid = Me.ReceiveRefundDataGridAmountPaid.DisplayIndex
        RcvRefPaid = Me.ReceiveRefundDataGridPaid.DisplayIndex
        RcvRefLUpdated = Me.ReceiveRefundDataGridLastUpdated.DisplayIndex

    End Sub

#Region "Journal Dialog Load"

    Private Sub JournalDialogLoad()

        Me.DialogJournalTabControl.TabPages.Remove(Me.DialogJournalExpensesTabPage)
        Me.DialogJournalTabControl.TabPages.Remove(Me.DialogJournalItemsTabPage)
        Me.DialogJournalTabControl.TabPages.Remove(Me.RecvPymtTabPage)
        Me.DialogJournalTabControl.TabPages.Remove(Me.DialogJournalPayBillTabPage)
        Me.DialogJournalTabControl.TabPages.Remove(Me.MakeRefundTabPage)
        Me.DialogJournalTabControl.TabPages.Remove(Me.ReceiveRefundTabPage)
        Me.DialogJournalTabControl.TabPages.Remove(Me.AttachmentsTabPage)
        Me.DialogJournalTabControl.TabPages.Remove(Me.TabPage1)


        Me.JounalLabel.Text = Journ

        'Me.DialogJournalCustomerBindingSource.Filter = "CustomerID = 0"
        'Me.DialogJournalTenantBindingSource.Filter = "TenantID = 0"
        'Me.DialogJournalLandLordBindingSource.Filter = "ClientID = 0"
        'Me.DialogJournalProviderBindingSource.Filter = "ProviderID = 0"
        Select Case _TransType
            Case 1 'Invoice Customer
                Call InvoiceLoad()
                Me.DialogJournalTabControl.Visible = True
                ItmTab = True
            Case 2 'Issue PO
                Call POLoad()
                Me.DialogJournalTabControl.Visible = True
                ExpTab = True
                ItmTab = True

            Case 3 'Make Payment
                Call PayBillLoad()
                Me.DialogJournalTabControl.Visible = True
                PayTab = True

            Case 4 'Receive Bill
                Call ReceiveBillLoad()
                Me.DialogJournalTabControl.Visible = True
                ExpTab = True
                ItmTab = True

            Case 5 'Receive Payment
                Call ReceivePaymentLoad()
                Me.DialogJournalTabControl.Visible = True
                RcvTab = True
                ' Call UncheckControls()
                If _TransType = 5 Then
                    Me.GroupWithUndepositedRadioButton.Visible = True
                    Me.InKindReceiveSplitContainer.SplitterDistance = 0
                    Me.DepositedToRadioButton.Visible = True
                    Me.DialogJournalDepositedToLabel.Visible = False
                    Me.JounalLabel.Text = "Member Incentive Repayment" 'For Now
                    Me.InKindReceiveSplitContainer.Panel2.Controls.Add(Me.DialogJournalRecvPymtDataGridView)
                    Me.InKindReceiveSplitContainer.Panel1Collapsed = True

                    'Reset the Paid 
                    Me.DialogRecvPymtBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And TransTypeID = 1 And AmtDue > 0 And Paid = False And TableID = 1 And NameID = " & 0)

                End If


            Case 6 'Receive Items
                Call ReceiveItemsLoad()
                Me.DialogJournalTabControl.Visible = True
                ExpTab = True
                ItmTab = True

            Case 7 'Receive Sales Order
                Call ReceiveSalesOrderLoad()
                Me.DialogJournalTabControl.Visible = True
                ItmTab = True

            Case 8 'Cash Sales
                Call CashSaleLoad()
                Me.DialogJournalTabControl.Visible = True
                ItmTab = True

            Case 9 'Bank Deposit
                Call BankDepositLoad()

            Case 10 'Bank Transfer
                Call BankTransferLoad()

            Case 11 'Issue Credit Memo
                Call IssueCrMemoLoad()
                Me.DialogJournalTabControl.Visible = True
                ItmTab = True

            Case 12 'Debit Memo
                Call ReceiveDrMemoLoad()
                Me.DialogJournalTabControl.Visible = True
                ExpTab = True
                ItmTab = True

            Case 13 'Stock Issuance
                Call IssueStockLoad()

            Case 14 'Cash Purchase
                Call CashPurchaseLoad()
                Me.DialogJournalTabControl.Visible = True
                ExpTab = True
                ItmTab = True

            Case 15 'Direct Debit
                Call ReceiveDirectDrLoad()

            Case 16 'Capitalisation
                Call CapitalisationLoad()

            Case 17 'Amortisation
                Call AmortisationLoad()

            Case 18 'Bank Charges
                Call BankChargesLoad()

            Case 19 'Bank Interest
                Call BankInterestLoad()

            Case 20 'Issue Quotation
                Call IssueQuotationLoad()
                Me.DialogJournalTabControl.Visible = True
                ItmTab = True

            Case 21 'Write Cheque
                Call WriteChequeLoad()
                Me.DialogJournalTabControl.Visible = True
                ExpTab = True
                ItmTab = True

            Case 22 'Make Refund
                Call MakeRefundLoad()
                Me.DialogJournalTabControl.Visible = True
                MkRfTab = True

            Case 23 'Receive Refund
                Call ReceiveRefundLoad()
                Me.DialogJournalTabControl.Visible = True
                RcvRfTab = True

        End Select

        Me.DialogJournalInclVATLabel.Visible = False

    End Sub

#Region "Transaction Types Load"

    '' 1 - Invoice Client
    Private Sub InvoiceLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.TabPage1)

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 7"
        Me.DialogJournalBSItemsBindingSource.Filter = "CompanyID =" & MyCompanyID


        'Filter Activities
        Me.BSActivityBindingSource.Filter = "Closed = False"
        Me.PLActivityBindingSource.Filter = "Closed = False"

        Dim custID As Integer = valCustomerID

        If _TransType = 8 Or _TransType = 1 Or _TransType = 11 Then
            If con.State = ConnectionState.Open Then con.Close()
            Me.OtherMemberBindingSource.DataSource = myGetData("SELECT * FROM Customer WHERE CustomerID <> " & CustID & " ORDER BY CustomerDetails")
            If con.State = ConnectionState.Open Then con.Close()
            Me.OtherFamilyMembersBindingSource.DataSource = myGetData("SELECT * FROM OtherFamilyMembers WHERE MemberID = " & CustID & " ORDER BY ID")
            If con.State = ConnectionState.Open Then con.Close()

        End If
        If _journalID = 0 Then

            Me.DialogJournalPaidLabel.Visible = False
            Me.DialogJournalPaidCheckBox.Visible = False

            Me.DialogJournalVoidLabel.Visible = False
            Me.DialogJournalVoidCheckBox.Visible = False

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

        Else

            Me.DialogJournalPaidLabel.Visible = True
            Me.DialogJournalPaidCheckBox.Enabled = False
            Me.DialogJournalPaidCheckBox.Visible = True

            Me.DialogJournalVoidLabel.Visible = True
            Me.DialogJournalVoidCheckBox.Enabled = False
            Me.DialogJournalVoidCheckBox.Visible = True

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

        End If

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "Invoice No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select

        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = True
        Me.DialogJournalPONoTextBox.Visible = True
        If _TableID = 3 Or _TableID = 4 Then
            Me.DialogJournalPONoLabel.Text = "    Lease No:"
        Else
            Me.DialogJournalPONoLabel.Text = "        PO No:"
        End If

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        'Me.DialogJournalDeliveredLabel.Text = "Received"
        Me.DialogJournalDeliveredLabel.Visible = True
        Me.DialogJournalDeliveredCheckBox.Visible = True

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.PayeeIDComboBox.Visible = False

        Me.DialogJournalBSDataGridQuan.Visible = False
        Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID = 1 or ItemTypeID = 3"
        If LoginGroupID = 3 Or LoginGroupID = 5 Then Me.DialogJournalBSItemsBindingSource.Sort = "ItemName ASC" Else Me.DialogJournalBSItemsBindingSource.Sort = "ItemID ASC"
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Text = "Date Sent:"
    End Sub

    '' 2 - Issue Purchase Order
    Private Sub POLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalExpensesTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.AttachmentsTabPage)

        'Me.DialogJournalPLDataGridJournalPLID.Visible = False
        'Me.DialogJournalBSDataGridJournalBSID.Visible = False
        'Me.DialogJournalRecvPymtDataGridView.Visible = False
        'Me.DialogJournalPayBillDataGridView.Visible = False

        'filter accounts
        'Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID

        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID IN(11, 12) And AccountID <> 54"

        ' Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID IN(11, 12) And AccountID <> 54 And CompanyID =" & MyCompanyID


        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 8"

        Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID = 2 or ItemTypeID = 3"
        Me.BSActivityBindingSource.Filter = "Closed = False"
        Me.PLActivityBindingSource.Filter = "Closed = False"


        If _journalID = 0 Then
            Me.DialogJournalDeliveredLabel.Visible = False
            Me.DialogJournalDeliveredCheckBox.Visible = False
            Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Else
            Me.DialogJournalEstimateToInvoiceButton.Text = "&To Bill"
            Me.DialogJournalEstimateToInvoiceButton.Visible = False
            Me.DialogJournalEstimateToInvoiceButton.Enabled = False
        End If

        Me.DialogJournalDeliveredLabel.Visible = True
        Me.DialogJournalDeliveredCheckBox.Visible = True

        Me.DialogJournalJournalNoLabel.Text = "      PO No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select


        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Text = "Expected:"
        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = True
        Me.DialogJournalBillRecdCheckBox.Visible = True

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = True
        Me.DialogJournalToBePrintedCheckBox.Visible = True

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 3 - Pay Bill
    ''' </summary>
    ''' <remarks></remarks>
    ''' 

    Private Sub PayBillLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalPayBillTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.AttachmentsTabPage)

        Me.DialogJournalPayBillDataGridJournalID.Visible = False

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID IN(11, 12) And AccountID <> 54"

        ' Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID IN (11, 12) And AccountID <> 54 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 8"
        Me.DialogJournalDepositedToBindingSource.Filter = "AccountTypeID = 6"

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = False

        'Show/Hide textboxes and labels


        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select


        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = False
        Me.ClassIDComboBox.Visible = False
        Me.DialogJournalClassEditButton.Visible = False

        If _TransType = 3 Then
            Me.DialogJournalAccountIDLabel.Location = New Point(3, 70)
            Me.AccountIDComboBox.Location = New Point(93, 67)
            Me.DialogJournalAccountEditButton.Location = New Point(283, 66)
        End If

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True
        Me.TotalAmtTextBox.Size = New Size(189, 20)

        Me.DialogJournalAddressLabel.Visible = False
        Me.DialogJournalAddressTextBox.Visible = False

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Text = "Due Date:"
        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = True
        Me.DialogJournalChequeNoLabel.Text = "   Cheque No:"
        Me.DialogJournalChequeNoTextBox.Visible = True

        Me.DialogJournalPymtMethodIDLabel.Visible = True
        Me.PymtMethodIDComboBox.Visible = True

        Me.DialogJournalMemoLabel.Visible = False
        Me.DialogJournalMemoTextBox.Visible = False

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = False
        Me.DialogJournalToBePrintedCheckBox.Visible = False

        Me.DialogJournalInclVATLabel.Visible = False
        Me.DialogJournalInclVATCheckBox.Visible = False

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False


        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = True
        Me.DialogJournalDepositedToLabel.Text = "Payment Ac:"
        Me.DialogJournalDepositedToLabel.Location = New Point(5, 152)
        Me.DepositedToComboBox.Visible = True
        Me.DepositedToComboBox.Location = New Point(93, 149)
        Me.DepositedToEditButton.Visible = True
        Me.DepositedToEditButton.Location = New Point(283, 149)

        Me.PayeeIDComboBox.Visible = False



    End Sub

    ''' <summary>
    ''' 4 - Receive Bill
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ReceiveBillLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        ' Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalExpensesTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.AttachmentsTabPage)

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 8"

        Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID = 2 or ItemTypeID = 3"
        Me.BSActivityBindingSource.Filter = "Closed = False"
        Me.PLActivityBindingSource.Filter = "Closed = False"
        If _journalID = 0 Then

            Me.DialogJournalBillRecdLabel.Visible = False
            Me.DialogJournalBillRecdCheckBox.Visible = False

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

            Me.DialogJournalPaidLabel.Visible = False
            Me.DialogJournalPaidCheckBox.Visible = False

        Else

            Me.DialogJournalBillRecdLabel.Visible = False
            Me.DialogJournalBillRecdCheckBox.Visible = False

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

            Me.DialogJournalPaidLabel.Visible = True
            Me.DialogJournalPaidCheckBox.Enabled = False
            Me.DialogJournalPaidCheckBox.Visible = True

        End If

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select

        Me.DialogJournalClassIDLabel.Text = "Funds From :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Text = "Due Date:"
        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = True
        Me.DialogJournalDeliveredCheckBox.Visible = True

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        ''Change the BS Grid Settings
        'Me.DialogJournalBSDataGridView.AllowUserToAddRows = False
        'Me.DialogJournalBSDataGridView.AllowUserToDeleteRows = False
        'Me.DialogJournalBSDataGridRate.ReadOnly = True
        'Me.DialogJournalBSDataGridRate.DefaultCellStyle.BackColor = Color.Silver
        'Me.DialogJournalBSDataGridItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        'Me.DialogJournalBSDataGridItemID.DefaultCellStyle.BackColor = Color.Silver
        'Me.DialogJournalBSDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        'Me.DialogJournalBSDataGridTaxID.DefaultCellStyle.BackColor = Color.Silver

        ''PL
        'Me.DialogJournalPLDataGridView.AllowUserToAddRows = False
        'Me.DialogJournalPLDataGridView.AllowUserToDeleteRows = False
        'Me.DialogJournalPLDataGridAccountID.ReadOnly = True
        'Me.DialogJournalPLDataGridDescription.ReadOnly = True
        'Me.DialogJournalPLDataGridTaxID.ReadOnly = True

        'Me.DialogJournalPLDataGridAccountID.DefaultCellStyle.BackColor = Color.Silver
        'Me.DialogJournalPLDataGridAccountID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        'Me.DialogJournalPLDataGridDescription.DefaultCellStyle.BackColor = Color.Silver
        'Me.DialogJournalPLDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        'Me.DialogJournalPLDataGridTaxID.DefaultCellStyle.BackColor = Color.Silver


        'If _journalID = 0 Then
        '    'Show the Combobox to select the journal
        '    Me.InvSaleNoComboBox.Visible = True
        '    Me.InvSalesNoLabel.Text = "PO/Item Rec:"
        '    Me.InvSalesNoLabel.Visible = True
        'End If

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 5 - Receive Payment
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ReceivePaymentLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.RecvPymtTabPage)
        Me.DialogJournalRecvPymtDataGridJournalID.Visible = False

        'filter accounts
        '  Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 7"
        Me.DialogJournalDepositedToBindingSource.Filter = "AccountTypeID = 6"
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID IN(11, 12) And AccountID <> 54"

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = False

        If _journalID = 0 Then

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

        Else

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

        End If

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select

        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = False
        Me.ClassIDComboBox.Visible = False
        Me.DialogJournalClassEditButton.Visible = False

        If _TransType = 5 Then
            Me.DialogJournalAccountIDLabel.Location = New Point(3, 70)
            Me.AccountIDComboBox.Location = New Point(93, 67)
            Me.DialogJournalAccountEditButton.Location = New Point(283, 66)
        End If

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = False
        Me.DialogJournalAddressTextBox.Visible = False

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = True
        Me.DialogJournalChequeNoLabel.Text = "   Cheque No:"
        Me.DialogJournalChequeNoTextBox.Visible = True

        Me.DialogJournalPymtMethodIDLabel.Visible = True
        Me.PymtMethodIDComboBox.Visible = True

        Me.DialogJournalMemoLabel.Visible = False
        Me.DialogJournalMemoTextBox.Visible = False

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = False
        Me.DialogJournalToBePrintedCheckBox.Visible = False

        Me.DialogJournalInclVATLabel.Visible = False
        Me.DialogJournalInclVATCheckBox.Visible = False

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Location = New Point(5, 154)
        Me.GroupWithUndepositedRadioButton.Visible = True
        Me.DepositedToRadioButton.Location = New Point(5, 178)
        Me.DepositedToRadioButton.Visible = True
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = True
        Me.DepositedToComboBox.Location = New Point(93, 176)
        Me.DepositedToEditButton.Visible = True
        Me.DepositedToEditButton.Location = New Point(283, 175)

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 6 - Receive Items
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ReceiveItemsLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalExpensesTabPage)

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 1 Or AccountTypeID = 2"

        Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID = 2 or ItemTypeID = 3"

        If _journalID = 0 Then

            Me.DialogJournalBillRecdLabel.Visible = False
            Me.DialogJournalBillRecdCheckBox.Visible = False

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

        Else

            Me.DialogJournalBillRecdLabel.Visible = True
            Me.DialogJournalBillRecdCheckBox.Visible = True

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

        End If

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select


        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = True
        Me.DialogJournalToBePrintedCheckBox.Visible = True

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False


        Me.DialogJournalBillRecdLabel.Visible = True
        Me.DialogJournalBillRecdCheckBox.Visible = True

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 7 - Receive Sales Order
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ReceiveSalesOrderLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 7"
        Me.DialogJournalBSItemsBindingSource.Filter = "CompanyID =" & MyCompanyID

        If _journalID = 0 Then

            Me.DialogJournalPaidLabel.Visible = False
            Me.DialogJournalPaidCheckBox.Visible = False

            Me.DialogJournalVoidLabel.Visible = False
            Me.DialogJournalVoidCheckBox.Visible = False

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False
            Me.DialogJournalEstimateToInvoiceButton.Visible = False

        Else

            Me.DialogJournalPaidLabel.Visible = True
            Me.DialogJournalPaidCheckBox.Visible = True

            Me.DialogJournalVoidLabel.Visible = True
            Me.DialogJournalVoidCheckBox.Visible = True

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True
            Me.DialogJournalEstimateToInvoiceButton.Text = "&To Invoice"
            Me.DialogJournalEstimateToInvoiceButton.Visible = True
            Me.DialogJournalEstimateToInvoiceButton.Enabled = True

        End If


        Me.DialogJournalJournalNoLabel.Text = "    Ref No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select

        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = True
        Me.DialogJournalPONoTextBox.Visible = True
        If _TableID = 3 Or _TableID = 4 Then
            Me.DialogJournalPONoLabel.Text = "    Lease No:"
        Else
            Me.DialogJournalPONoLabel.Text = "        PO No:"
        End If

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 8 - Cash Sale
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CashSaleLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.TabPage1)

        Me.DialogJournalTabControl.TabPages.Add(Me.AttachmentsTabPage)
        Me.OrderItemsCheckBox.Visible = True
        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 6"
        Me.DialogJournalBSItemsBindingSource.Filter = "CompanyID =" & MyCompanyID

        Me.JournalBSDataGridItemCode.Visible = False
        Me.DialogJournalBSDataGridQuan.Visible = True
        Me.DialogJournalBSDataGridAmount.Visible = True
        Me.DialogJournalBSDataGridTaxID.Visible = False
        Me.DialogJournalBSDataGridTaxAmt.Visible = False
        Me.DialogJournalBSDataGridRate.HeaderText = "Amount"
        Me.DialogJournalBSDataGridAmount.HeaderText = "Total"

        Me.DialogBSTaxAddButton.Visible = False

        Dim custID As Integer = valCustomerID

        If _TransType = 8 Or _TransType = 1 Or _TransType = 11 Then
            If con.State = ConnectionState.Open Then con.Close()
            Me.OtherMemberBindingSource.DataSource = myGetData("SELECT * FROM Customer WHERE CustomerID <> " & custID & " ORDER BY CustomerDetails")
            If con.State = ConnectionState.Open Then con.Close()
            Me.OtherFamilyMembersBindingSource.DataSource = myGetData("SELECT * FROM OtherFamilyMembers WHERE MemberID = " & custID & " ORDER BY ID")
            If con.State = ConnectionState.Open Then con.Close()

        End If

        If _journalID = 0 Then

            Me.DialogJournalPaidLabel.Visible = False
            Me.DialogJournalPaidCheckBox.Visible = False

            Me.DialogJournalVoidLabel.Visible = False
            Me.DialogJournalVoidCheckBox.Visible = False

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

        Else

            Me.DialogJournalPaidLabel.Visible = True
            Me.DialogJournalPaidCheckBox.Visible = True

            Me.DialogJournalVoidLabel.Visible = True
            Me.DialogJournalVoidCheckBox.Visible = True

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

        End If

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "    Ref No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select

        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = True
        Me.DialogJournalPONoTextBox.Visible = True
        If _TableID = 3 Or _TableID = 4 Then
            Me.DialogJournalPONoLabel.Text = "    Lease No:"
        Else
            Me.DialogJournalPONoLabel.Text = "        PO No:"
        End If

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = True
        Me.PymtMethodIDComboBox.Visible = True

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = True
        Me.DialogJournalDeliveredCheckBox.Visible = True

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.DialogJournalPONoTextBox.Visible = False
        Me.DialogJournalPONoLabel.Visible = False

        Me.PayeeIDComboBox.Visible = False

        Me.DialogJournalBSDataGridQuan.Visible = False
        Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID = 1"

        If LoginGroupID = 3 Or LoginGroupID = 5 Then Me.DialogJournalBSItemsBindingSource.Sort = "ItemID ASC" Else Me.DialogJournalBSItemsBindingSource.Sort = "ItemID ASC"
        'Me.DialogJournalDateDueLabel.Text = "Date Sent:"
        'Me.DialogJournalBSItemsBindingSource.Sort = "ItemID ASC"
    End Sub

    ' 9 - Bank Deposit
    Private Sub BankDepositLoad()

    End Sub

    ''' <summary>
    ''' 10 - Bank Transfer
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub BankTransferLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = False

        'filter accounts
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 6"
        Me.DialogJournalDepositedToBindingSource.Filter = "AccountTypeID = 6"

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = False

        'Show/Hide textboxes and labels
        Me.DialogJournalCustomerSupplierLabel.Visible = False
        Me.DialogJournalCustomerSupplierLabel.Text = "Member:"

        Me.SupplierIDComboBox.Visible = False
        Me.CustomerIDComboBox.Visible = False
        Me.DialogJournalCustomerSupplierEditButton.Visible = False

        Me.DialogJournalClassIDLabel.Text = "TransferTo:"
        Me.DialogJournalClassIDLabel.Visible = True

        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DepositedToComboBox.Location = New Point(93, 67)
        Me.DepositedToEditButton.Visible = True
        Me.DepositedToEditButton.Location = New Point(283, 66)

        Me.DialogJournalAccountIDLabel.Text = "TransferFrom:"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "TransferAmt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = False
        Me.DialogJournalAddressTextBox.Visible = False

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = True
        Me.PymtMethodIDComboBox.Visible = True

        Me.DialogJournalMemoLabel.Visible = False
        Me.DialogJournalMemoTextBox.Visible = False

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = False
        Me.DialogJournalToBePrintedCheckBox.Visible = False

        'Me.DialogJournalInclVATLabel.Visible = False
        'Me.DialogJournalInclVATCheckBox.Visible = False

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = True

        Me.SourceActBalTextBox.Location = New Point(350, 42)
        Me.SourceActBalTextBox.Visible = True
        Me.DestinyActTextBox.Location = New Point(350, 68)
        Me.DestinyActTextBox.Visible = True

        Me.DialogJournalTotalAmtLabel.Location = New Point(287, 97)
        Me.TotalAmtTextBox.Size = New Point(100, 20)
        Me.TotalAmtTextBox.Location = New Point(350, 94)

        Me.TransferMemoLabel.Location = New Point(3, 97)
        Me.TransferMemoTextBox.Location = New Point(93, 94)
        Me.TransferMemoTextBox.Size = New Point(189, 42)

        Me.TransferMemoTextBox.Visible = True
        Me.TransferMemoLabel.Visible = True

        Me.FundClassLabelLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.FundClassLabelLabel.Location = New Point(4, 167)
        Me.ClassIDComboBox.Location = New Point(91, 164)
        Me.DialogJournalClassEditButton.Location = New Point(283, 163)

        Me.PayeeIDComboBox.Visible = False
        Me.SearchButton.Visible = False

        Me.FundClassLabelLabel.Visible = False
        Me.ClassIDComboBox.Visible = False
        Me.DialogJournalClassEditButton.Visible = False


    End Sub

    ''' <summary>
    ''' 11 - Issue Credit Memo
    ''' </summary>
    ''' <remarks></remarks>
    ''' 
    Private Sub IssueCrMemoLoad()

        'Change the BS Grid Settings
        Me.DialogJournalBSDataGridView.AllowUserToAddRows = False
        Me.DialogJournalBSDataGridView.AllowUserToDeleteRows = False
        Me.DialogJournalBSDataGridRate.ReadOnly = True
        Me.DialogJournalBSDataGridRate.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalBSDataGridItemID.ReadOnly = True
        Me.DialogJournalBSDataGridItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.DialogJournalBSDataGridItemID.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalBSDataGridTaxID.ReadOnly = True
        Me.DialogJournalBSDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.DialogJournalBSDataGridTaxID.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalBSDataGridTaxAmt.ReadOnly = True
        Me.DialogJournalBSDataGridTaxAmt.DefaultCellStyle.BackColor = Color.Silver
        Me.JournalBSDataGridItemCode.ReadOnly = True
        Me.JournalBSDataGridItemCode.DefaultCellStyle.BackColor = Color.Silver
        Me.JournalBSdgridActivityID.ReadOnly = True
        Me.JournalBSdgridActivityID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.JournalBSdgridActivityID.DefaultCellStyle.BackColor = Color.Silver

        ''PL
        'Me.DialogJournalPLDataGridView.AllowUserToAddRows = False
        'Me.DialogJournalPLDataGridView.AllowUserToDeleteRows = False
        'Me.DialogJournalPLDataGridAccountID.ReadOnly = True
        'Me.DialogJournalPLDataGridDescription.ReadOnly = True
        'Me.DialogJournalPLDataGridTaxID.ReadOnly = True

        'Me.DialogJournalPLDataGridAccountID.DefaultCellStyle.BackColor = Color.Silver
        'Me.DialogJournalPLDataGridAccountID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        'Me.DialogJournalPLDataGridDescription.DefaultCellStyle.BackColor = Color.Silver
        'Me.DialogJournalPLDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        'Me.DialogJournalPLDataGridTaxID.DefaultCellStyle.BackColor = Color.Silver

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.TabPage1)
        Me.DialogJournalTabControl.TabPages.Add(Me.AttachmentsTabPage)

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 7"
        'Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID <> 5"

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "  Ref No:"

        Me.TotalAmtTextBox.ReadOnly = True

        If _journalID = 0 Then

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

        Else

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

        End If

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select


        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = True
        Me.DialogJournalPONoTextBox.Visible = True
        If _TableID = 3 Or _TableID = 4 Then
            Me.DialogJournalPONoLabel.Text = "    Lease No:"
        Else
            Me.DialogJournalPONoLabel.Text = "        PO No:"
        End If

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = True
        Me.DialogJournalDeliveredCheckBox.Visible = True

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.PayeeIDComboBox.Visible = False

        If _journalID = 0 Then
            'Show the Combobox to select the journal
            Me.InvSaleNoComboBox.Visible = True
            Me.InvSalesNoLabel.Text = "Transactn. No"
            Me.InvSalesNoLabel.Visible = True
        End If
        Me.DialogJournalBSDataGridQuan.Visible = False

    End Sub

    ''' <summary>
    ''' 12 - Issue Debit Memo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ReceiveDrMemoLoad()

        'Change the BS Grid Settings
        Me.DialogJournalBSDataGridView.AllowUserToAddRows = False
        Me.DialogJournalBSDataGridView.AllowUserToDeleteRows = False
        Me.DialogJournalBSDataGridRate.ReadOnly = True
        Me.DialogJournalBSDataGridRate.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalBSDataGridItemID.ReadOnly = True
        Me.DialogJournalBSDataGridItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.DialogJournalBSDataGridItemID.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalBSDataGridTaxID.ReadOnly = True
        Me.DialogJournalBSDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.DialogJournalBSDataGridTaxID.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalBSDataGridTaxAmt.ReadOnly = True
        Me.DialogJournalBSDataGridTaxAmt.DefaultCellStyle.BackColor = Color.Silver
        Me.JournalBSDataGridItemCode.ReadOnly = True
        Me.JournalBSDataGridItemCode.DefaultCellStyle.BackColor = Color.Silver
        Me.JournalBSdgridActivityID.ReadOnly = True
        Me.JournalBSdgridActivityID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.JournalBSdgridActivityID.DefaultCellStyle.BackColor = Color.Silver


        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalExpensesTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.AttachmentsTabPage)

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 8"
        Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID <> 5 And CompanyID =" & MyCompanyID

        If _journalID = 0 Then

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

        Else

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

        End If

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "   Ref No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select

        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoLabel.Text = "   Cheque No:"
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = True
        Me.DialogJournalDeliveredCheckBox.Visible = True

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.PayeeIDComboBox.Visible = False

        'Change the BS Grid Settings
        Me.DialogJournalBSDataGridView.AllowUserToAddRows = False
        Me.DialogJournalBSDataGridView.AllowUserToDeleteRows = False
        Me.DialogJournalBSDataGridRate.ReadOnly = True
        Me.DialogJournalBSDataGridRate.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalBSDataGridItemID.ReadOnly = True
        Me.DialogJournalBSDataGridItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.DialogJournalBSDataGridItemID.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalBSDataGridTaxID.ReadOnly = False
        Me.DialogJournalBSDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.DialogJournalBSDataGridTaxID.DefaultCellStyle.BackColor = Color.Silver

        'PL
        Me.DialogJournalPLDataGridView.AllowUserToAddRows = False
        Me.DialogJournalPLDataGridView.AllowUserToDeleteRows = False
        Me.DialogJournalPLDataGridAccountID.ReadOnly = True
        Me.DialogJournalPLDataGridDescription.ReadOnly = True
        Me.DialogJournalPLDataGridTaxID.ReadOnly = True

        Me.DialogJournalPLDataGridAccountID.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalPLDataGridAccountID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.DialogJournalPLDataGridDescription.DefaultCellStyle.BackColor = Color.Silver
        Me.DialogJournalPLDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        Me.DialogJournalPLDataGridTaxID.DefaultCellStyle.BackColor = Color.Silver


        If _journalID = 0 Then
            'Show the Combobox to select the journal
            Me.InvSaleNoComboBox.Visible = True
            Me.InvSalesNoLabel.Text = "PO No"
            Me.InvSalesNoLabel.Visible = True
        End If

    End Sub


    ''' <summary>
    ''' 13 - Issue Stock
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub IssueStockLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)
        ' Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalExpensesTabPage)

        'filter accounts
        'Me.DialogJournalBSItemsBindingSource.Filter = "CompanyID =" & MyCompanyID

        If _journalID = 0 Then

            Me.DialogJournalPaidLabel.Visible = False
            Me.DialogJournalPaidCheckBox.Visible = False

            Me.DialogJournalVoidLabel.Visible = False
            Me.DialogJournalVoidCheckBox.Visible = False

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

        Else

            Me.DialogJournalPaidLabel.Visible = True
            Me.DialogJournalPaidCheckBox.Enabled = False
            Me.DialogJournalPaidCheckBox.Visible = True

            Me.DialogJournalVoidLabel.Visible = True
            Me.DialogJournalVoidCheckBox.Enabled = False
            Me.DialogJournalVoidCheckBox.Visible = True

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

        End If

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "Ref No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Me.DialogJournalCustomerSupplierLabel.Visible = True
        Me.DialogJournalCustomerSupplierLabel.Text = "Employee:"
        Me.SupplierIDComboBox.Visible = False
        Me.CustomerIDComboBox.Visible = True
        Me.DialogJournalCustomerSupplierEditButton.Visible = True

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select


        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = False
        Me.AccountIDComboBox.Visible = False
        Me.DialogJournalAccountEditButton.Visible = False

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = True
        Me.DialogJournalPONoTextBox.Visible = True
        If _TableID = 3 Or _TableID = 4 Then
            Me.DialogJournalPONoLabel.Text = "    Lease No:"
        Else
            Me.DialogJournalPONoLabel.Text = "        PO No:"
        End If

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalInclVATLabel.Visible = False
        Me.DialogJournalInclVATCheckBox.Visible = False

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        'Me.DialogJournalDeliveredLabel.Text = "Received"
        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 14 - Cash Purchase
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CashPurchaseLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalExpensesTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.AttachmentsTabPage)

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 6"

        Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID = 2 or ItemTypeID = 3"

        If _journalID = 0 Then

            Me.DialogJournalBillRecdLabel.Visible = False
            Me.DialogJournalBillRecdCheckBox.Visible = False

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

        Else

            Me.DialogJournalBillRecdLabel.Visible = True
            Me.DialogJournalBillRecdCheckBox.Visible = True

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

        End If

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select

        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Text = "Due Date:"
        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = True
        Me.PymtMethodIDComboBox.Visible = True

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = True
        Me.DialogJournalDeliveredCheckBox.Visible = True

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 15 - Receive Direct Debit
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ReceiveDirectDrLoad()

    End Sub

    ''' <summary>
    ''' 16 - Capitalisation
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CapitalisationLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = False

        'filter accounts
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 3 Or AccountTypeID = 4 Or AccountTypeID = 6 Or AccountTypeID = 8"
        Me.DialogJournalDepositedToBindingSource.Filter = "AccountID = 31"

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = False

        'Show/Hide textboxes and labels
        Me.DialogJournalCustomerSupplierLabel.Visible = False
        Me.DialogJournalCustomerSupplierLabel.Text = "Member:"

        Me.SupplierIDComboBox.Visible = False
        Me.CustomerIDComboBox.Visible = False
        Me.DialogJournalCustomerSupplierEditButton.Visible = False

        Me.DialogJournalClassIDLabel.Text = "Capital  A/C:"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = False
        Me.DialogJournalClassEditButton.Visible = False
        Me.DepositedToComboBox.Location = New Point(93, 67)
        Me.DepositedToEditButton.Visible = True
        Me.DepositedToEditButton.Location = New Point(283, 66)

        Me.DialogJournalAccountIDLabel.Text = "Source  A/C:"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Amount:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = False
        Me.DialogJournalAddressTextBox.Visible = False

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = False
        Me.DialogJournalMemoTextBox.Visible = False

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = False
        Me.DialogJournalToBePrintedCheckBox.Visible = False

        Me.DialogJournalInclVATLabel.Visible = False
        Me.DialogJournalInclVATCheckBox.Visible = False

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = True


        Me.SourceActBalTextBox.Location = New Point(350, 42)
        Me.SourceActBalTextBox.Visible = True
        Me.DestinyActTextBox.Location = New Point(350, 68)
        Me.DestinyActTextBox.Visible = True

        Me.DialogJournalTotalAmtLabel.Location = New Point(287, 97)
        Me.TotalAmtTextBox.Size = New Point(100, 20)
        Me.TotalAmtTextBox.Location = New Point(350, 94)

        Me.TransferMemoLabel.Location = New Point(3, 97)
        Me.TransferMemoTextBox.Location = New Point(93, 94)
        Me.TransferMemoTextBox.Size = New Point(189, 42)

        Me.TransferMemoTextBox.Visible = True
        Me.TransferMemoLabel.Visible = True

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 17 - Amortisation
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub AmortisationLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = False

        'filter accounts
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 1 Or AccountTypeID = 2"
        Me.DialogJournalDepositedToBindingSource.Filter = "AccountID = 33"

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = False

        'Show/Hide textboxes and labels
        Me.DialogJournalCustomerSupplierLabel.Visible = False
        Me.DialogJournalCustomerSupplierLabel.Text = "Member:"

        Me.SupplierIDComboBox.Visible = False
        Me.CustomerIDComboBox.Visible = False
        Me.DialogJournalCustomerSupplierEditButton.Visible = False

        Me.DialogJournalClassIDLabel.Text = "Amortisation A/C:"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = False
        Me.DialogJournalClassEditButton.Visible = False
        Me.DepositedToComboBox.Location = New Point(93, 67)
        Me.DepositedToEditButton.Visible = True
        Me.DepositedToEditButton.Location = New Point(283, 66)


        Me.DialogJournalAccountIDLabel.Text = "Asset  A/C:"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Amount:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = False
        Me.DialogJournalAddressTextBox.Visible = False

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = False
        Me.DialogJournalMemoTextBox.Visible = False

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = False
        Me.DialogJournalToBePrintedCheckBox.Visible = False

        Me.DialogJournalInclVATLabel.Visible = False
        Me.DialogJournalInclVATCheckBox.Visible = False

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = True

        Me.SourceActBalTextBox.Location = New Point(350, 42)
        Me.SourceActBalTextBox.Visible = True
        Me.DestinyActTextBox.Location = New Point(350, 68)
        Me.DestinyActTextBox.Visible = True

        Me.DialogJournalTotalAmtLabel.Location = New Point(287, 97)
        Me.TotalAmtTextBox.Size = New Point(100, 20)
        Me.TotalAmtTextBox.Location = New Point(350, 94)

        Me.TransferMemoLabel.Location = New Point(3, 97)
        Me.TransferMemoTextBox.Location = New Point(93, 94)
        Me.TransferMemoTextBox.Size = New Point(189, 42)

        Me.TransferMemoTextBox.Visible = True
        Me.TransferMemoLabel.Visible = True

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 18 - Enter Bank Charges
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub BankChargesLoad()

    End Sub

    ''' <summary>
    ''' 19 - Enter Bank Interest
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub BankInterestLoad()

    End Sub

    ''' <summary>
    ''' 20 - Issue Quotation
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub IssueQuotationLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 7"
        Me.DialogJournalBSItemsBindingSource.Filter = "CompanyID =" & MyCompanyID

        If _journalID = 0 Then
            Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Else
            Me.DialogJournalEstimateToInvoiceButton.Text = "&To Invoice"
            Me.DialogJournalEstimateToInvoiceButton.Visible = True
            Me.DialogJournalEstimateToInvoiceButton.Enabled = True
        End If

        Me.DialogJournalJournalNoLabel.Text = "            No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select

        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = True
        Me.ClassIDComboBox.Visible = True
        Me.DialogJournalClassEditButton.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = False
        Me.DialogJournalToBePrintedCheckBox.Visible = False

        Me.DialogJournalInclVATLabel.Visible = False
        Me.DialogJournalInclVATCheckBox.Visible = False

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False

        Me.PayeeIDComboBox.Visible = False

    End Sub

    ''' <summary>
    ''' 21 - Write Cheque
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub WriteChequeLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalItemsTabPage)
        Me.DialogJournalTabControl.TabPages.Add(Me.DialogJournalExpensesTabPage)

        'Me.DialogJournalPLDataGridJournalPLID.Visible = False
        'Me.DialogJournalBSDataGridJournalBSID.Visible = False
        'Me.DialogJournalRecvPymtDataGridView.Visible = False
        'Me.DialogJournalPayBillDataGridView.Visible = False

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 6"

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "            No:"

        Me.TotalAmtTextBox.ReadOnly = True

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select

        'PAYEE FILTERING
        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.ClassIDComboBox.Visible = False
        Me.DialogJournalClassEditButton.Visible = False

        Me.DialogJournalCustomerSupplierLabel.Visible = False
        Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
        Me.SupplierIDComboBox.Visible = False
        Me.CustomerIDComboBox.Visible = False
        Me.DialogJournalCustomerSupplierEditButton.Visible = False


        Me.PayeeIDComboBox.Location = New Point(93, 67)
        Me.DialogJournalClassIDLabel.Text = "Payee"
        Me.PayeeIDComboBox.Visible = True
        Me.DialogJournalClassIDLabel.Visible = True

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Amount:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = True
        Me.DialogJournalAddressTextBox.Visible = True

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True
        Me.DialogJournalDatedDateTimePicker.Value = Date.Now()

        Me.DialogJournalDateDueLabel.Text = "Due Date:"
        Me.DialogJournalDateDueLabel.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = False
        Me.DialogJournalChequeNoTextBox.Visible = False

        Me.DialogJournalPymtMethodIDLabel.Visible = False
        Me.PymtMethodIDComboBox.Visible = False

        Me.DialogJournalMemoLabel.Visible = True
        Me.DialogJournalMemoTextBox.Visible = True

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = True
        Me.DialogJournalToBePrintedCheckBox.Visible = True

        'Me.DialogJournalInclVATLabel.Visible = True
        'Me.DialogJournalInclVATCheckBox.Visible = True

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = False
        Me.DepositedToEditButton.Visible = False


        Call LoadPayeeList()

    End Sub

    ''' <summary>
    ''' 22 - Make Refund
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MakeRefundLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.MakeRefundTabPage)
        Me.DialogJournalPayBillDataGridJournalID.Visible = False

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 8"
        Me.DialogJournalDepositedToBindingSource.Filter = "AccountTypeID = 6"

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = False

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select


        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = False
        Me.ClassIDComboBox.Visible = False
        Me.DialogJournalClassEditButton.Visible = False

        If _TransType = 22 Then
            Me.DialogJournalAccountIDLabel.Location = New Point(3, 70)
            Me.AccountIDComboBox.Location = New Point(93, 67)
            Me.DialogJournalAccountEditButton.Location = New Point(283, 66)
        End If

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = False
        Me.DialogJournalAddressTextBox.Visible = False

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Text = "Due Date:"
        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = True
        Me.DialogJournalChequeNoLabel.Text = "   Cheque No:"
        Me.DialogJournalChequeNoTextBox.Visible = True

        Me.DialogJournalPymtMethodIDLabel.Visible = True
        Me.PymtMethodIDComboBox.Visible = True

        Me.DialogJournalMemoLabel.Visible = False
        Me.DialogJournalMemoTextBox.Visible = False

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = False
        Me.DialogJournalToBePrintedCheckBox.Visible = False

        Me.DialogJournalInclVATLabel.Visible = False
        Me.DialogJournalInclVATCheckBox.Visible = False

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Visible = False
        Me.DepositedToRadioButton.Visible = False
        Me.DialogJournalDepositedToLabel.Visible = True
        Me.DialogJournalDepositedToLabel.Text = "Payment Ac:"
        Me.DialogJournalDepositedToLabel.Location = New Point(5, 152)
        Me.DepositedToComboBox.Visible = True
        Me.DepositedToComboBox.Location = New Point(93, 149)
        Me.DepositedToEditButton.Visible = True
        Me.DepositedToEditButton.Location = New Point(283, 149)

        Me.PayeeIDComboBox.Visible = False


    End Sub

    ''' <summary>
    ''' 23 - Receive Refund
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ReceiveRefundLoad()

        'Show required tabs
        Me.DialogJournalTabControl.Visible = True
        Me.DialogJournalTabControl.TabPages.Add(Me.ReceiveRefundTabPage)
        Me.DialogJournalRecvPymtDataGridJournalID.Visible = False

        'filter accounts
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12 And CompanyID =" & MyCompanyID
        Me.DialogJournalJAccountsBindingSource.Filter = "AccountTypeID = 7"
        Me.DialogJournalDepositedToBindingSource.Filter = "AccountTypeID = 6"

        Me.DialogJournalEstimateToInvoiceButton.Visible = False
        Me.DialogJournalJournalNoLabel.Text = "     Ref No:"

        Me.TotalAmtTextBox.ReadOnly = False

        If _journalID = 0 Then

            Me.DialogJournalToBePrintedLabel.Visible = False
            Me.DialogJournalToBePrintedCheckBox.Visible = False

        Else

            Me.DialogJournalToBePrintedLabel.Visible = True
            Me.DialogJournalToBePrintedCheckBox.Visible = True

        End If

        'Show/Hide textboxes and labels

        Select Case _TableID

            Case 1 'Customer

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                Me.SupplierIDComboBox.Visible = False
                Me.CustomerIDComboBox.Visible = True
                Me.DialogJournalCustomerSupplierEditButton.Visible = True

            Case 2 'Supplier

                Me.DialogJournalCustomerSupplierLabel.Visible = True
                Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                Me.SupplierIDComboBox.Visible = True
                Me.CustomerIDComboBox.Visible = False
                Me.DialogJournalCustomerSupplierEditButton.Visible = True
                Me.SupplierIDComboBox.Size = New Size(189, 20)

        End Select


        Me.DialogJournalClassIDLabel.Text = "Class :"
        Me.DialogJournalClassIDLabel.Visible = False
        Me.ClassIDComboBox.Visible = False
        Me.DialogJournalClassEditButton.Visible = False

        If _TransType = 23 Then
            Me.DialogJournalAccountIDLabel.Location = New Point(3, 70)
            Me.AccountIDComboBox.Location = New Point(93, 67)
            Me.DialogJournalAccountEditButton.Location = New Point(283, 66)
        End If

        Me.DialogJournalAccountIDLabel.Text = "Account :"
        Me.DialogJournalAccountIDLabel.Visible = True
        Me.AccountIDComboBox.Visible = True
        Me.DialogJournalAccountEditButton.Visible = True

        Me.DialogJournalTotalAmtLabel.Text = "Total Amt:"
        Me.DialogJournalTotalAmtLabel.Visible = True
        Me.TotalAmtTextBox.Visible = True

        Me.DialogJournalAddressLabel.Visible = False
        Me.DialogJournalAddressTextBox.Visible = False

        Me.DialogJournalDatedLabel.Visible = True
        Me.DialogJournalDatedDateTimePicker.Visible = True

        Me.DialogJournalDateDueLabel.Visible = True
        Me.DialogJournalDateDueDateTimePicker.Visible = True

        Me.DialogJournalAmountPaidLabel.Visible = False
        Me.DialogJournalAmountPaidTextBox.Visible = False

        Me.AmtDueLabel.Visible = False
        Me.AmtDueTextBox.Visible = True

        Me.DialogJournalPONoLabel.Visible = False
        Me.DialogJournalPONoTextBox.Visible = False

        Me.DialogJournalChequeNoLabel.Visible = True
        Me.DialogJournalChequeNoLabel.Text = "   Cheque No:"
        Me.DialogJournalChequeNoTextBox.Visible = True

        Me.DialogJournalPymtMethodIDLabel.Visible = True
        Me.PymtMethodIDComboBox.Visible = True

        Me.DialogJournalMemoLabel.Visible = False
        Me.DialogJournalMemoTextBox.Visible = False

        Me.DialogJournalCustMsgLabel.Visible = True
        Me.DialogJournalCustMsgTextBox.Visible = True

        Me.DialogJournalBillRecdLabel.Visible = False
        Me.DialogJournalBillRecdCheckBox.Visible = False

        Me.DialogJournalPaidLabel.Visible = False
        Me.DialogJournalPaidCheckBox.Visible = False

        Me.DialogJournalVoidLabel.Visible = False
        Me.DialogJournalVoidCheckBox.Visible = False

        Me.DialogJournalToBePrintedLabel.Visible = False
        Me.DialogJournalToBePrintedCheckBox.Visible = False

        Me.DialogJournalInclVATLabel.Visible = False
        Me.DialogJournalInclVATCheckBox.Visible = False

        Me.UndepositedLabel.Visible = False
        Me.DialogJournalUndepositedCheckBox.Visible = False

        Me.DialogJournalDeliveredLabel.Visible = False
        Me.DialogJournalDeliveredCheckBox.Visible = False

        Me.GroupWithUndepositedRadioButton.Location = New Point(5, 154)
        Me.GroupWithUndepositedRadioButton.Visible = True
        Me.DepositedToRadioButton.Location = New Point(5, 178)
        Me.DepositedToRadioButton.Visible = True
        Me.DialogJournalDepositedToLabel.Visible = False
        Me.DepositedToComboBox.Visible = True
        Me.DepositedToComboBox.Location = New Point(93, 176)
        Me.DepositedToEditButton.Visible = True
        Me.DepositedToEditButton.Location = New Point(283, 175)

        Me.PayeeIDComboBox.Visible = False

    End Sub

#End Region

#End Region

#End Region

#Region "Declarations"

    Dim MyReturnedID As Integer = 0
    Dim MyDrCrAmt As Double = 0.0

    Dim converted As Boolean = False
    Dim convertedID As Integer = 0

    Dim ReceiveItmsfromPO As Boolean = False

    Dim BillfrmPO As Boolean = False


    Private frmLoaded As Boolean = False
    Private _journalID As Integer
    Private _clientID As Integer
    Private _accountID As Integer

    Dim rowPLCount As Integer = 0
    Dim colPLCount As Integer = 0
    Dim rowBSCount As Integer = 0
    Dim colBSCount As Integer = 0


    Dim _TransAct As Integer
    Dim _Supplier As Integer
    Dim _Customer As Integer
    Dim _ClassofTrans As Integer
    Dim _DepositTo As Integer
    Dim _PymtID As Integer
    Dim _PayeeID As Integer

    Dim Classcount As Integer
    Dim Journcount As Integer

    Dim DepositTocount As Integer
    Dim Pymtcount As Integer
    Dim Accountcount As Integer
    Dim Suppliercount As Integer
    Dim Customercount As Integer
    Dim Payeecount As Integer

    Dim valClassID As Integer = 0
    Dim valDepositToID As Integer = 0
    Dim valPymtID As Integer = 0
    Dim valAccountID As Integer = 0
    Dim valSupplierID As Integer = 0
    Dim valCustomerID As Integer = 0
    Dim valPayeeID As Integer = 0

    Dim myAR_APActID As Integer = 0

#End Region

#Region "Journal Decleration"

    Dim JNewID As Integer
    Dim JNewNo As String

    Dim _ChrtJournalID As Integer
    Dim _ChrtTransType As Integer
    Dim _ChrtJCrDrID As Integer
    Dim _ChrtJDCrDrID As Integer
    Dim _ChrtPosting As Boolean
    Dim _ChrtClosedFY As Boolean
    Dim ChrtJourn As String

    Dim ChrtJournNo As String
    Dim ChrtJournDate As Date
    Dim ChrtJournNameID As Integer
    Dim ChrtJournTableName As String
    Dim ChrtJournNoGen As String


    Private ReconCounter As Integer

    Private PassedJID As Integer
    Private PassedItmID As Integer
    Dim valTransTypeID As Integer = 0

    Dim TaxableAmt As Double = 0

    Dim Amt As Double = 0
    Dim Rate As Double = 0
    Dim Quan As Double = 0
    Dim TaxAmt As Double = 0
    Dim TaxRate As Double = 0

    Dim PLAmt As Double = 0
    Dim PLTaxAmt As Double = 0
    Dim BSTaxAmt As Double = 0
    Dim PLTaxRate As Double = 0
    Dim BSTaxRate As Double = 0

    Dim TotalAmt As Double = 0
    Dim PLTotalAmt As Double = 0
    Dim BSTotalAmt As Double = 0

    Dim TotalAmtNoDisc As Double = 0
    Dim BSTotalAmtNoDisc As Double = 0
    Dim BSTaxAmtNoDisc As Double = 0

    'PL
    Dim PLdJPLID As Integer
    Dim PLdJID As Integer
    Dim PLdDesc As Integer
    Dim PLdAct As Integer
    Dim PLdAmt As Integer
    Dim PLdTax As Integer
    Dim PLdTAmt As Integer
    Dim PLdDrCr As Integer
    Dim PLdRecon As Integer
    Dim PLdLUpdated As Integer

    'BS
    Dim BSdJBSID As Integer
    Dim BSdJID As Integer
    Dim BSdDesc As Integer
    Dim BSdItem As Integer
    Dim BSdQuan As Integer
    Dim BSdRate As Integer
    Dim BSdAmt As Integer
    Dim BSdTax As Integer
    Dim BSdTAmt As Integer
    Dim BSdAct As Integer
    Dim BSdRecon As Integer
    Dim BSdDrCr As Integer
    Dim BSdLUpdated As Integer

    Dim BSVisible As Integer

    'Receive Payment
    Dim RcvPymtJID As Integer
    Dim RcvPymtAppTo As Integer
    Dim RcvPymtDated As Integer
    Dim RcvPymtDesc As Integer
    Dim RcvPymtJNo As Integer
    Dim RcvPymtTotalAmt As Integer
    Dim RcvPymtAmtDue As Integer
    Dim RcvPymtCredits As Integer
    Dim RcvPymtPayment As Integer
    Dim RcvPymtAmtPaid As Integer
    Dim RcvPymtPaid As Integer
    Dim RcvPymtLUpdated As Integer

    'Pay Bill
    Dim PayBillJID As Integer
    Dim PayBillAppTo As Integer
    Dim PayBillDateDue As Integer
    Dim PayBillDesc As Integer
    Dim PayBillSupplier As Integer
    Dim PayBillJNo As Integer
    Dim PayBillTotalAmt As Integer
    Dim PayBillAmtDue As Integer
    Dim PayBillCredits As Integer
    Dim PayBillPayment As Integer
    Dim PayBillAmtPaid As Integer
    Dim PayBillPaid As Integer
    Dim PayBillLUpdated As Integer


    'Make Refund
    Dim MakeRefJID As Integer
    Dim MakeRefAppTo As Integer
    Dim MakeRefDated As Integer
    Dim MakeRefDesc As Integer
    Dim MakeRefJNo As Integer
    Dim MakeRefTotalAmt As Integer
    Dim MakeRefAmtDue As Integer
    Dim MakeRefCredits As Integer
    Dim MakeRefPayment As Integer
    Dim MakeRefAmtPaid As Integer
    Dim MakeRefPaid As Integer
    Dim MakeRefLUpdated As Integer
    Dim MakeRefStudentID As Integer


    'Receive Refund
    Dim RcvRefJID As Integer
    Dim RcvRefAppTo As Integer
    Dim RcvRefDated As Integer
    Dim RcvRefDesc As Integer
    Dim RcvRefJNo As Integer
    Dim RcvRefTotalAmt As Integer
    Dim RcvRefAmtDue As Integer
    Dim RcvRefCredits As Integer
    Dim RcvRefPayment As Integer
    Dim RcvRefAmtPaid As Integer
    Dim RcvRefPaid As Integer
    Dim RcvRefLUpdated As Integer


    'Payment
    Dim JRcvPymtPay As Double = 0
    Dim JRcvPymtAmtDue As Double = 0
    Dim JRcvPymtOrigAmt As Double = 0
    Dim JRcvPymtCredits As Double = 0

    Dim JBillPymtPay As Double = 0
    Dim JBillPymtAmtDue As Double = 0
    Dim JBillPymtOrigAmt As Double = 0
    Dim JBillPymtCredits As Double = 0

    Dim JMakeRefPay As Double = 0
    Dim JMakeRefAmtDue As Double = 0
    Dim JMakeRefOrigAmt As Double = 0
    Dim JMakeRefCredits As Double = 0

    Dim JRcvRefPay As Double = 0
    Dim JRcvRefAmtDue As Double = 0
    Dim JRcvRefOrigAmt As Double = 0
    Dim JRcvRefCredits As Double = 0

    Dim rtnJID As Integer = 0
    Dim PrevDrCrMemoUnits() As Double

#End Region

#Region "Bill Declarations"

    Dim bAccountID As Integer = 0
    Dim bClassID As Integer = 0
    Dim bSupplierID As Integer = 0
    Dim bTotalAmt As Double = 0.0
    Dim bAddress As String = ""
    Dim bRefNo As String = ""
    Dim bDelivered As Boolean = False
    Dim bMemo As String = ""
    Dim bPONo As String = ""
    Dim bPOID As Integer = 0
    Dim bAmtDue As Double = 0.0

    Dim PO4Bill As Boolean = False

#End Region

#Region "Array Variables"

    Dim bsGridActive As Boolean = False
    Dim plGridActive As Boolean = False

    Dim bsr As Integer = 0
    Dim bsc As Integer = 0
    Dim plr As Integer = 0
    Dim plc As Integer = 0

    Dim BSCloneArray(bsr, bsc) As String
    Dim PLCloneArray(plr, plc) As String

#End Region

#Region "Journal Buttons"

    Private Sub SaveMemorisedProcedure()

        'Check the Application Selection
        If appAccounts = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy Accounts to access this module!" & vbCrLf & _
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

        FormatMe(TotalAmtTextBox)
        FormatMe(Me.SourceActBalTextBox)
        FormatMe(Me.DestinyActTextBox)

        Select Case _TransType

            Case 10, 16, 17

                If CDec(Me.TotalAmtTextBox.Text) > CDec(Me.SourceActBalTextBox.Text) Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Amount should not be greater than the Source Account Balance!"

                    Exit Sub
                    Exit Select

                End If
        End Select

        If Me.InvSaleNoComboBox.Visible = True Then
            If Me.InvSaleNoComboBox.SelectedIndex = -1 Then

                If _TransType = 6 Or _TransType = 12 Then
                    MainMDI.StatusLabel.Text = "Select Purchase Order!"
                    Exit Sub
                ElseIf _TransType = 11 Then
                    MainMDI.StatusLabel.Text = "Select Receipt No.!"
                    Exit Sub
                ElseIf _TransType = 4 Then
                    MainMDI.StatusLabel.Text = "No PO or Item Receipt Selected!"
                    Exit Sub
                End If

            End If
        End If

        FormatMe(Me.ExchangeRateTextBox)
        If Me.ExchangeRateTextBox.Visible = True Then
            If Me.ExchangeRateTextBox.Text <= 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Exchange Rate should be greater than Zero"
                Exit Sub

            End If
            ExRate = Me.ExchangeRateTextBox.Text
        Else
            ExRate = 1.0
            FCurrencyID = 0
        End If

        If JournalValidate() = True Then

            If Me.DialogJournalEstimateToInvoiceButton.Visible = True Then

                If Me.DialogJournalEstimateToInvoiceButton.Enabled = False Then


                    If _TransType = 2 Then 'PO To bill

                        'Assign Values
                        converted = True

                        _TableID = 2
                        _TransType = 4 'Bill
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Bill "
                        JournNoGen = "Bill "

                    ElseIf _TransType = 7 Then 'Sales Order to Invoice

                        'Assign Values
                        converted = True

                        _TransType = 1 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Invoice"
                        JournNoGen = "Inv "
                        JounalLabel.Text = Journ

                    ElseIf _TransType = 20 Then 'Quotation to Invoice

                        'Assign Values
                        converted = True

                        _TransType = 1 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = False 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Invoice"
                        JournNoGen = "Inv "
                        JounalLabel.Text = Journ

                    End If

                End If

            End If


            Call MainSaveJournal()

            Call RefreshJournalList()

            'Open the Scheduler form

            Dim frm As New SchedulerDialog

            With frm

                .DataSource = .MyDataSet
                .SchID = 0
                .JournalID = JNewID
                .JournalNo = JNewNo
                .TransTypeID = _TransType
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Me.Close()

        End If

    End Sub

    Private Function GetExpenses() As Boolean

        Dim TotalBal As Double = 0.0
        Dim myAmt As Double = 0.0
        Dim DrCrID As Integer = 0
        Dim myBankID As Integer = 0
        Dim ProjRate As Double = 1.0
        Dim ActID As Integer = 4
        Dim ProjID As Integer = 1
        Dim Rate As Double = 1.0
        Dim TransCurrID As Integer = 1
        Dim BankCurrID As Integer = 1

        'Projections
        Dim currentDate As DateTime = DateTime.Now
        Dim startDate As DateTime = currentDate.AddMinutes(-30) ' 30 minutes ago
        Dim endDate As DateTime = currentDate ' Current time

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim Str As String = ""

        Dim AmmendID As Integer = 0
        Dim AmmendStr As String = ""

        Dim isExists = False


        Str = "SELECT * FROM Journal WHERE ClassID = " & GetCurrentClassID() & " And CustomerID = " & GetCurrentCustomerID() & " And TotalAmt = " & TotalAmt & " And LastUpDated >= #" & startDate & "#" & " And LastUpDated <= #" & endDate & "#"

        rows.CommandText = Str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Do While dr.Read()
            myAmt = 0.0
            DrCrID = 0
            Rate = 1.0
            myBankID = 0
            isExists = True
            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Amount") Is DBNull.Value Then myAmt = dr("Amount")
            If Not dr("ExchangeRate") Is DBNull.Value Then Rate = dr("ExchangeRate")
            If Not dr("AccountID") Is DBNull.Value Then myBankID = dr("AccountID")
            If Not dr("CurrencyID") Is DBNull.Value Then TransCurrID = dr("CurrencyID")


            BankCurrID = 1 'ProjectsCurrency

            ProjRate = CDbl(Me.ExchangeRateTextBox.Text)

            'Check for Undeposited funds/Customers/ banksCurrency
            'Check Customer Currency money
            'Check Undeposited Funds

            If myBankID = 4 Then
            Else
                If TransCurrID <> BankCurrID Then
                    'Get the Current Rates
                    If DrCrID = 1 Then 'Debit

                        If BankCurrID > 1 Then
                            If TransCurrID > 1 Then
                                TotalBal += ((myAmt * Rate) / ProjRate)
                            Else
                                TotalBal += ((myAmt / Rate) / ProjRate)
                            End If
                        Else
                            TotalBal += (myAmt * Rate)

                        End If
                    ElseIf DrCrID = 2 Then 'Credit

                        If TransCurrID > 1 Then
                            TotalBal -= ((myAmt * Rate) / ProjRate)

                        Else
                            TotalBal -= ((myAmt / Rate) / ProjRate)
                        End If
                    Else
                        TotalBal -= (myAmt * Rate)
                    End If

                Else

                    If DrCrID = 1 Then 'Debit
                        TotalBal += (myAmt)
                    ElseIf DrCrID = 2 Then 'Credit
                        TotalBal -= (myAmt)
                    End If

                End If
            End If
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return isExists

    End Function


    Private Function IsSimilarTransactionExists() As Boolean

        'Projections
        Dim currentDate As DateTime = DateTime.Now
        Dim startDate As DateTime = currentDate.AddMinutes(-30) ' 30 minutes ago
        Dim endDate As DateTime = currentDate ' Current time

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim Str As String = ""

        Dim isExists = False
        Str = "SELECT * FROM Journal WHERE ClassID = " & GetCurrentClassID() & " And CustomerID = " & GetCurrentCustomerID() & " And TotalAmt = " & TotalAmt & " And LastUpDated >= #" & startDate & "#" & " And LastUpDated <= #" & endDate & "#"

        rows.CommandText = Str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Do While dr.Read()
            isExists = True
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return isExists
    End Function

    ''' <summary>
    ''' Save and Close Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    ''' 

#Region ""
#Region "Journal"

    'Journal
    Dim isNew As Boolean = True
    Dim myJID As Integer = 0
    Dim dtd As Date = Date.Today()
    Dim jNo As String = "Ref"
    Dim PONo As String = ""
    Dim chqNo As String = ""
    Dim ttpID As Integer = 0
    Dim actID As Integer = 0
    Dim mainActID As Integer = 0
    Dim undepGp As Boolean = False
    Dim depTo As Boolean = True
    Dim depToID As Integer = 0
    Dim DrCrID As Integer = 0
    Dim tAmt As Double = 0.0
    Dim suppID As Integer = 0
    Dim custID As Integer = 0
    Dim tenID As Integer = 0
    Dim lldID As Integer = 0
    Dim amtpd As Double = 0.0
    Dim bal As Double = 0.0
    Dim amtdue As Double = 0.0
    Dim credits As Double = 0.0
    Dim pymt As Double = 0.0
    Dim nameID As Integer = 0
    Dim tblID As Integer = 2
    Dim tblName As String = "Company"
    Dim clsID As Integer = 1
    Dim pymthID As Integer = 0
    Dim address As String = ""
    Dim memo As String = ""
    Dim cusMsg As String = ""
    Dim billRcd As Boolean = False
    Dim billed As Boolean = False
    Dim credit As Boolean = False
    Dim incVAT As Boolean = False
    Dim toPrint As Boolean = False
    Dim unDep As Boolean = False
    Dim delvd As Boolean = True
    Dim paid As Boolean = False
    Dim void As Boolean = False
    Dim refund As Boolean = False
    Dim refunded As Boolean = False
    Dim reconciled As Boolean = False
    Dim opening As Boolean = False
    Dim posted As Boolean = True
    Dim active As Boolean = True
    Dim FYclose As Boolean = False
    Dim ConvJID As Integer = 0
    Dim Conv As Boolean = False
    Dim ExchRate As Double = 1.0
    Dim linkedto As Integer = 0
    Dim Curr As Integer = CoHomeCurrID

    'BS
    Dim myBSID As Integer = 0
    Dim jID As Integer = 0
    Dim itemID As Integer = 38 'Rental Service
    Dim desc As String = ""
    Dim taxID As Integer = 0
    Dim ItmactID As Integer = 48 'Rental Income

    'ActPost
    Dim jBSID As Integer = 0
    Dim jPLID As Integer = 0
    Dim dated As Date = Date.Today()
    Dim PostactID As Integer = 0

    Dim InvNewID As Integer = 0
    Dim PayNewID As Integer = 0
    Dim RefNo As String = ""
    Dim InvNo As String = ""

    Dim ActivityID As Integer = 1

#End Region

#End Region


    Private Sub PostExpenseLiability(ByVal PassedConvID As Integer)

        'Now affect the bank

        'Delete the PassedJournalID first

        Dim Ks As Integer = DeleteRecordSQL("Journal", "ConvertedJID = " & PassedConvID)

        suppID = valSupplierID
        jNo = "Conference Fund Remittance "
        ttpID = _TransType
        tblID = _TableID 'Company
        actID = GetCurrentAccountID()
        ActivityID = 1

        nameID = custID

        address = ""
        memo = Me.DialogJournalMemoTextBox.Text
        desc = memo

        tblName = JournTableName

        ItmactID = 52 'Ministry Expense

        cusMsg = memo
        Quan = 1
        actID = valClassID


        Rate = TotalAmt
        Amt = TotalAmt
        tAmt = Amt
        amtdue = 0.0

        paid = False
        'ExchRate = ExRate
        'Curr = FCurrencyID
        dtd = Me.DialogJournalDatedDateTimePicker.Value.Date

        active = True

        ConvJID = PassedConvID 'The official Journal
        clsID = valClassID

        'check not to post journal if Pay groupbox is disabled

        Call SaveJournal(True, 0, dtd.Date, jNo, PONo, chqNo, ttpID, valClassID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, True, ExchRate, Curr)

        If con.State = ConnectionState.Open Then con.Close()
        myJID = GetMyTableNewID("JournalID", "Journal")
        If con.State = ConnectionState.Open Then con.Close()

        jNo = TransactionSerialGen(myJID, ttpID)
        jBSID = 0
        jPLID = 0
        InvNo = jNo

        'Cr Bank
        Call SaveActPosting(True, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, 2, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

        ' draw liabili
        Call SaveActPosting(True, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, valClassID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


        If con.State = ConnectionState.Open Then con.Close()
    End Sub

    Private Sub PostBankTransfers(ByVal PassedConvID As Integer)

        'Now affect the bank

        'Delete the PassedJournalID first

        Dim Ks As Integer = DeleteRecordSQL("Journal", "ConvertedJID = " & PassedConvID)

        suppID = 0
        jNo = "Fund Trust Collections "
        ttpID = _TransType
        tblID = _TableID 'Company
        actID = GetCurrentAccountID()
        ActivityID = 1

        nameID = custID

        address = ""
        memo = Me.DialogJournalMemoTextBox.Text
        desc = memo

        tblName = JournTableName

        ItmactID = 52 'Ministry Expense

        cusMsg = memo
        Quan = 1
        actID = valClassID


        Rate = TotalAmt
        Amt = TotalAmt
        tAmt = Amt
        amtdue = 0.0

        paid = False
        'ExchRate = ExRate
        'Curr = FCurrencyID
        dtd = Me.DialogJournalDatedDateTimePicker.Value.Date

        active = True

        ConvJID = PassedConvID 'The official Journal

        'check not to post journal if Pay groupbox is disabled

        Call SaveJournal(True, 0, dtd.Date, jNo, PONo, chqNo, ttpID, valClassID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, True, ExchRate, Curr)

        If con.State = ConnectionState.Open Then con.Close()
        myJID = GetMyTableNewID("JournalID", "Journal")
        If con.State = ConnectionState.Open Then con.Close()

        jNo = TransactionSerialGen(myJID, ttpID)
        jBSID = 0
        jPLID = 0
        InvNo = jNo

        'Cr Bank
        Call SaveActPosting(True, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, valClassID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, valDepositToID, valClassID)

        ' draw liabili
        Call SaveActPosting(True, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, 2, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, valDepositToID, valClassID)


        If con.State = ConnectionState.Open Then con.Close()
    End Sub


    Private hasSelectedTransfers As Boolean = False

    Private Sub PostContribution()
        ' First check if this member already has a posting for this Sabbath date
        If CheckExistingContribution() Then
            Exit Sub
        End If

        ' Rest of your posting logic goes here
        ' ...
    End Sub

    Private Function CheckExistingContribution() As Boolean
        Try
            ' Get the selected member ID and date
            Dim memberID As Integer = GetCurrentCustomerID()
            Dim sabbathDate As Date = Me.DialogJournalDatedDateTimePicker.Value.Date

            ' Calculate date range (from midnight to 23:59:59)
            Dim startDate As Date = sabbathDate
            Dim endDate As Date = sabbathDate.AddDays(1).AddSeconds(-1)

            ' MS Access specific query with date parameters
            Dim query As String = "SELECT JournalNo, Amount, ItemName, Dated, JournalID " & _
                                 "FROM ActivityContributionsQuery " & _
                                 "WHERE CustomerID = @CustomerID " & _
                                 "AND Dated BETWEEN @StartDate AND @EndDate"

            ' MS Access connection using OleDb
            Using connection As New OleDbConnection(GetConString)
                Using command As New OleDbCommand(query, connection)
                    command.Parameters.AddWithValue("@CustomerID", memberID)
                    command.Parameters.AddWithValue("@StartDate", startDate)
                    command.Parameters.AddWithValue("@EndDate", endDate)

                    connection.Open()
                    Using reader As OleDbDataReader = command.ExecuteReader()
                        If reader.HasRows Then
                            reader.Read()
                            Dim journalNo As String = reader("JournalNo").ToString()
                            Dim amount As Decimal = CDec(reader("Amount"))
                            Dim itemName As String = reader("ItemName").ToString()
                            Dim existingDate As Date = CDate(reader("Dated"))
                            Dim ExistingJID As Integer = CInt(reader("JournalID"))

                            ' Prepare the detailed message
                            Dim message As New StringBuilder()
                            message.AppendLine("A Tithe & Offering Contribution already exists for this Sabbath date:")
                            message.AppendLine()
                            message.AppendLine("Type: " & itemName)
                            message.AppendLine("Amount: " & amount.ToString("N2"))
                            message.AppendLine("Receipt No: " & journalNo)
                            message.AppendLine("Posted on: " & existingDate.ToString("dd/MM/yyyy HH:mm"))
                            message.AppendLine()
                            message.Append("Do you want to locate this transaction in Contributions list?")

                            ' Show the message with only Yes option
                            Dim result As DialogResult = MessageBox.Show(
                                message.ToString(),
                                "A Tithes & Offerings Contribution Found",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning,
                                MessageBoxDefaultButton.Button1)

                            If result = DialogResult.Yes Then
                                ' Open the JournalList dialog with search criteria
                                Me.Dispose()
                                Me.Close()
                                Dim journalListForm As New JournalList()
                                ' Assuming your form has these properties to search by
                                'journalListForm.SearchJournalNo = journalNo
                                journalListForm.SearchJournalID = ExistingJID
                                journalListForm.ShowDialog()
                            End If

                            Return True ' Indicate that duplicate was found
                        End If
                    End Using
                End Using
            End Using

            Return False ' No duplicate found
        Catch ex As Exception
            MessageBox.Show("Error checking for existing contributions:{vbCrLf}{ex.Message}",
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
            Return False
        End Try
    End Function


    Public Function GetBankBalance(ByVal BankID As Integer, ByVal dated As Date, ByVal chkDate As Boolean, Optional ByVal isTrustFund As Boolean = False)

        Dim myBal As Double = 0.0
        Dim amt As Double = 0.0
        Dim myDated As Date = Date.Today()
        Dim DrCrID As Integer = 0
        Dim TTranstypeID As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader

        Dim Rows As New OleDbCommand

        'Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
        'Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date

        'Dim mySDated As Date = Me.StartDateDateTimePicker.Value.Date
        'Dim myEDated As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

        ' Dim DateStr As String = " And Dated >= #" & mySDated & "# And Dated <= #" & myEDated & "#"
        '  Dim DateStr As String = " And Dated <= #" & myEDated & "#"
        isTrustFund = True

        If isTrustFund Then
            ' DateStr = " And Dated >= #" & mySDated & "# And Dated <= #" & myEDated & "#"
            mySQLString = "SELECT * FROM ActPosting WHERE TransTypeID IN(27, 29, 30, 16) And AccountID = " & BankID & " ORDER BY JournalID DESC"

        End If

        Rows.CommandText = mySQLString
        Rows.Connection = con
        dr = Rows.ExecuteReader()


        Do While dr.Read()
            DrCrID = 0
            amt = 0.0

            If Not dr("Amount") Is DBNull.Value Then amt = dr("Amount")
            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Dated") Is DBNull.Value Then myDated = dr("Dated")
            If Not dr("TransTypeID") Is DBNull.Value Then TTranstypeID = dr("TransTypeID")

            If isTrustFund Then

                If DrCrID = 2 Then myBal += amt Else myBal -= amt

            Else
                If chkDate = True And myDated.Date > dated.Date Then
                    If DrCrID = 1 Then myBal += amt Else myBal -= amt
                Else
                    If DrCrID = 1 Then myBal += amt Else myBal -= amt
                End If

            End If
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Return myBal

    End Function

    Private Sub DialogJournalSaveCloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalSaveCloseButton.Click

        'Check the Application Selection
        If appAccounts = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy Accounts to access this module!" & vbCrLf & _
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

        FormatMe(Me.SourceActBalTextBox)
        FormatMe(Me.DestinyActTextBox)

        FormatMe(Me.ExchangeRateTextBox)
        If Me.ExchangeRateTextBox.Visible = True Then
            If Me.ExchangeRateTextBox.Text <= 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Exchange Rate should be greater than Zero"
                Exit Sub

            End If
            ExRate = Me.ExchangeRateTextBox.Text
        Else
            ExRate = 1.0
            FCurrencyID = 0
        End If

        Select Case _TransType

            Case 10, 16, 17

                If CDec(Me.TotalAmtTextBox.Text) > CDec(Me.SourceActBalTextBox.Text) Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Amount should not be greater than the Source Account Balance!"

                    Exit Sub
                    Exit Select

                End If

        End Select

        'May be the code is not needed here bro

        FormatMe(TotalAmtTextBox)

        Dim isPostNow As Boolean = False

        If _TransType = 14 Or _TransType = 3 Then
            Dim ExpAmt As Double = CDec(Me.TotalAmtTextBox.Text)
            Dim BActID As Integer = GetCurrentClassID()
            Dim FundAccBal As Decimal = GetBankBalance(BActID, Date.Today(), False, True)

            If ExpAmt > FundAccBal Then

                Dim Result As DialogResult = MessageBox.Show("The selcted Fund Account has insufficient funds to make the payment!" & vbCrLf & _
                "Aborting process...........", "Direct Expense Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If Result = Windows.Forms.DialogResult.Yes Then
                    Try
                        Exit Sub

                    Catch ex As Exception
                        MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                    End Try
                End If
                Exit Sub


            End If


        End If

        If Me.InvSaleNoComboBox.Visible = True Then
            If Me.InvSaleNoComboBox.SelectedIndex = -1 Then

                If _TransType = 6 Or _TransType = 12 Then
                    MainMDI.StatusLabel.Text = "Select Purchase Order!"
                    Exit Sub
                ElseIf _TransType = 11 Then
                    MainMDI.StatusLabel.Text = "Select Receipt No.!"
                    Exit Sub
                ElseIf _TransType = 4 Then
                    MainMDI.StatusLabel.Text = "No PO or Item Receipt Selected!"
                    Exit Sub
                End If

            End If
        End If


        ' Check if the FileListBox contains any items

        'If _TransType = 2 Or _TransType = 14 Or _TransType = 4 Or _TransType = 3 Or _TransType = 11 Or _TransType = 12 Or _TransType = 10 Then

        '    If FileListBox.Items.Count = 0 Then
        '        ' If no files are attached, show a message and exit the subroutine
        '        MessageBox.Show("Please attach a signed proof document before continuing.", "No File Attached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        Return
        '    End If

        'End If

        Dim transferDetails As New StringBuilder()
        Dim totalAmount As Decimal = 0

        If _TransType = 8 Or _TransType = 1 Then

            For i As Integer = 0 To DialogJournalBSDataGridView.Rows.Count - 2 ' Subtract 2 to skip the last row (count is 1-based, index is 0-based)
                Dim row As DataGridViewRow = DialogJournalBSDataGridView.Rows(i)

                ' Check if checkbox is ticked (commented out in your original)
                ' Dim chkSelect As DataGridViewCheckBoxCell = TryCast(row.Cells("dgvSelects"), DataGridViewCheckBoxCell)
                ' If chkSelect IsNot Nothing AndAlso Convert.ToBoolean(chkSelect.Value) Then

                hasSelectedTransfers = True

                ' Get transfer details
                Dim fromAccount As String = row.Cells("DialogJournalBSDataGridItemID").Value.ToString()
                Dim amount As Decimal = Convert.ToDecimal(row.Cells("DialogJournalBSDataGridAmount").Value)
                Dim toAccount As String = GetFieldVal("Items", "ItemName", "ItemID = " & fromAccount)

                ' Add to summary with spacing and Kshs format
                transferDetails.AppendLine()
                transferDetails.AppendLine(String.Format(toAccount & " Contribution of Kshs {0:N2} ", amount, fromAccount))
                transferDetails.AppendLine() ' Adds extra blank line after each transfer
                totalAmount += amount

                ' End If (commented out in your original)
            Next

            Dim CustName As String = Me.CustomerIDComboBox.Text

            ' Then in your confirmation message:
            Dim confirmationMessage As New StringBuilder()
            confirmationMessage.AppendLine("YOU ARE ABOUT TO POST THESE CONTRIBUTION: TO " & CustName)
            confirmationMessage.AppendLine("------------------------------------")
            confirmationMessage.AppendLine()
            confirmationMessage.Append(transferDetails.ToString())
            confirmationMessage.AppendLine("------------------------------------")
            confirmationMessage.AppendLine(String.Format("TOTAL AMOUNT: Kshs {0:N2}", TotalAmt))
            confirmationMessage.AppendLine()
            confirmationMessage.AppendLine("THIS PROCESS IS IRREVERSIBLE.")
            confirmationMessage.AppendLine("CONFIRM TO PROCEED OR EXIT IF NOT SURE.")
            confirmationMessage.AppendLine("------------------------------------")
            ' Check if any transfers were selected
            If Not hasSelectedTransfers Then
                MessageBox.Show("Please select at least one Contribution type to proceed.", "No Contributions Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Show confirmation dialog
            Dim result As DialogResult = MessageBox.Show(
                confirmationMessage.ToString(),
                "Confirm postings for Dates and Name of Member",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2)

            If result = DialogResult.Yes Then
                ' User confirmed - proceed with transfers
                '  ProcessTransfers()
            Else
                Exit Sub
                MessageBox.Show("Postings cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If


        If _TransType = 14 Then

            For i As Integer = 0 To DialogJournalPLDataGridView.Rows.Count - 2 ' Subtract 2 to skip the last row (count is 1-based, index is 0-based)
                Dim row As DataGridViewRow = DialogJournalPLDataGridView.Rows(i)

                ' Check if checkbox is ticked (commented out in your original)
                ' Dim chkSelect As DataGridViewCheckBoxCell = TryCast(row.Cells("dgvSelects"), DataGridViewCheckBoxCell)
                ' If chkSelect IsNot Nothing AndAlso Convert.ToBoolean(chkSelect.Value) Then

                hasSelectedTransfers = True

                ' Get transfer details
                Dim fromAccount As String = row.Cells("DialogJournalPLDataGridAccountID").Value.ToString()
                Dim amount As Decimal = Convert.ToDecimal(row.Cells("DialogJournalPLDataGridAmount").Value)
                Dim toAccount As String = GetFieldVal("Accounts", "Account", "AccountID = " & fromAccount)

                ' Add to summary with spacing and Kshs format
                transferDetails.AppendLine()
                transferDetails.AppendLine(String.Format(toAccount & " Expense of Kshs {0:N2} ", amount, fromAccount))
                transferDetails.AppendLine() ' Adds extra blank line after each transfer
                totalAmount += amount

                ' End If (commented out in your original)
            Next

            Dim CustName As String = Me.CustomerIDComboBox.Text

            ' Then in your confirmation message:
            Dim confirmationMessage As New StringBuilder()
            confirmationMessage.AppendLine("YOU ARE ABOUT TO POST THESE EXPESNES: ON " & Me.SupplierIDComboBox.Text & " FROM " & Me.ClassIDComboBox.Text & " FUNDS")
            confirmationMessage.AppendLine("------------------------------------")
            confirmationMessage.AppendLine()
            confirmationMessage.Append(transferDetails.ToString())
            confirmationMessage.AppendLine("------------------------------------")
            confirmationMessage.AppendLine(String.Format("TOTAL AMOUNT: Kshs {0:N2}", TotalAmt))
            confirmationMessage.AppendLine()
            confirmationMessage.AppendLine("THIS PROCESS IS IRREVERSIBLE.")
            confirmationMessage.AppendLine("CONFIRM TO PROCEED OR EXIT IF NOT SURE.")
            confirmationMessage.AppendLine("------------------------------------")
            ' Check if any transfers were selected
            If Not hasSelectedTransfers Then
                MessageBox.Show("Please select at least one Expense line to proceed.", "No Expense Lines", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Show confirmation dialog
            Dim result As DialogResult = MessageBox.Show(
                confirmationMessage.ToString(),
                "Confirm postings for Dates and Name of Supplier and the Expense Line",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2)

            If result = DialogResult.Yes Then
                ' User confirmed - proceed with transfers
                '  ProcessTransfers()
            Else
                Exit Sub
                MessageBox.Show("Postings cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        End If

        If JournalValidate() = True Then


            ' Check if a similar transaction already exists
            If IsSimilarTransactionExists() Then
                ' Notify the user that a similar transaction exists
                Dim result As DialogResult = MessageBox.Show(
                    "A similar transaction that was posted 30mins ago already exists in the system. Do you want to proceed anyway?",
                    "Duplicate Transaction",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)

                ' If the user chooses "No," exit the subroutine
                If result = DialogResult.No Then
                    MessageBox.Show("Transaction canceled.", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
            End If

            If _TransType = 8 And _journalID = 0 Then 'New Posting
                If CheckExistingContribution() Then
                    Exit Sub
                End If

            End If

            'Put it here

            If _TransType = 8 Then

                DialogJournalPymtMethodIDLabel.Text = "Cash"
                NewCreditsTextBox.Text = 0

                If DialogJournalBSDataGridView.Rows.Count > 0 Then
                    frmTender._GrandTotalTextBox = Me.TotalAmtTextBox
                    frmTender._CashTextBox = Me.TotalAmtTextBox
                    frmTender._ChangeTextBox = Me.NewCreditsTextBox
                    ' frmTender._SaveButton = Me.btnSave
                    frmTender._PaymentModeLabel = DialogJournalPymtMethodIDLabel
                    frmTender._Total = TotalAmtTextBox.Text
                    frmTender.ShowDialog()
                End If

            End If


            If _TransType = 14 Or _TransType = 3 Then

            End If
            If Me.DialogJournalEstimateToInvoiceButton.Visible = True Then

                If Me.DialogJournalEstimateToInvoiceButton.Enabled = False Then


                    If _TransType = 2 Then 'PO To bill

                        'Assign Values
                        converted = True

                        _TableID = 2
                        _TransType = 4 'Bill
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Bill "
                        JournNoGen = "Bill "

                    ElseIf _TransType = 7 Then 'Sales Order to Invoice

                        'Assign Values
                        converted = True

                        _TransType = 1 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Invoice"
                        JournNoGen = "Inv "
                        JounalLabel.Text = Journ

                    ElseIf _TransType = 20 Then 'Quotation to Invoice

                        'Assign Values
                        converted = True

                        _TransType = 1 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Invoice"
                        JournNoGen = "Inv "
                        JounalLabel.Text = Journ

                    End If

                End If

            End If


            Call MainSaveJournal()

            Call RefreshJournalList()

            Me.Close()

        End If

    End Sub

    ''' <summary>
    ''' Save and New Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogJournalSaveNewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalSaveNewButton.Click

        'Check the Application Selection
        If appAccounts = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy Accounts to access this module!" & vbCrLf & _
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

        FormatMe(TotalAmtTextBox)
        FormatMe(Me.SourceActBalTextBox)
        FormatMe(Me.DestinyActTextBox)

        FormatMe(Me.ExchangeRateTextBox)
        If Me.ExchangeRateTextBox.Visible = True Then
            If Me.ExchangeRateTextBox.Text <= 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Exchange Rate should be greater than Zero"
                Exit Sub

            End If
            ExRate = Me.ExchangeRateTextBox.Text
        Else
            ExRate = 1.0
            FCurrencyID = 0
        End If

        Select Case _TransType

            Case 10, 16, 17

                If CDec(Me.TotalAmtTextBox.Text) > CDec(Me.SourceActBalTextBox.Text) Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Amount should not be greater than the Source Account Balance!"

                    Exit Sub
                    Exit Select

                End If

        End Select

        If Me.InvSaleNoComboBox.Visible = True Then
            If Me.InvSaleNoComboBox.SelectedIndex = -1 Then

                If _TransType = 6 Or _TransType = 12 Then
                    MainMDI.StatusLabel.Text = "Select Purchase Order!"
                    Exit Sub
                ElseIf _TransType = 11 Then
                    MainMDI.StatusLabel.Text = "Select Receipt No.!"
                    Exit Sub
                ElseIf _TransType = 4 Then
                    MainMDI.StatusLabel.Text = "No PO or Item Receipt Selected!"
                    Exit Sub
                End If

            End If
        End If

        If JournalValidate() = True Then

            If Me.DialogJournalEstimateToInvoiceButton.Visible = True Then

                If Me.DialogJournalEstimateToInvoiceButton.Enabled = False Then

                    If _TransType = 2 Then 'PO To bill

                        'Assign Values
                        converted = True

                        _TableID = 2
                        _TransType = 4 'Bill
                        _JCrDrID = 2 'Credit
                        _JDCrDrID = 1 'Debit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Bill "
                        JournNoGen = "Bill "

                    ElseIf _TransType = 7 Then 'Sales Order to Invoice

                        'Assign Values
                        converted = True

                        _TransType = 1 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Invoice"
                        JournNoGen = "Inv "
                        JounalLabel.Text = Journ

                    ElseIf _TransType = 20 Then 'Quotation to Invoice

                        'Assign Values
                        converted = True

                        _TransType = 1 'Invoice
                        _JCrDrID = 1 'Debit
                        _JDCrDrID = 2 'Credit
                        _Posting = True 'Account Posting
                        _ClosedFY = False 'Closed FY
                        Journ = "Invoice"
                        JournNoGen = "Inv "
                        JounalLabel.Text = Journ

                    End If

                End If

                Me.DialogJournalEstimateToInvoiceButton.Visible = False

            End If

            Call MainSaveJournal()


            _journalID = 0
            Call JournalDialogLoad()


            Me.DialogJournalBindingSource.Filter = "JournalID =" & _journalID
            Me.DialogJournalBSBindingsource.Filter = "JournalID =" & _journalID
            Me.DialogJournalPLBindingsource.Filter = "JournalID =" & _journalID
            'reset to NOT Clone, in case clone had been run before
            Me.CloneCheckBox.Checked = False
            '.JounalLabel.Text = Journ

            Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
            Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)


            ' call procedures to do calculations and value assignment
            Call ProcedureGroup()

            Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
            Me.PymtMethodIDComboBox.SelectedValue = 1
            Me.DialogJournalChequeNoTextBox.Visible = False
            Me.DialogJournalChequeNoLabel.Visible = False

            OperationID = 1 'Add

            MainMDI.StatusLabel.Text = "Creating new record ... "

        End If 'end save procedure

    End Sub

    ''' <summary>
    ''' Reset Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogJournalResetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalResetButton.Click

        Call ResetProcedure()
        If ToInv = True Then
            Me.UnusedCreditsTextBox.Visible = False
            Me.UnusedCreditsLabel.Visible = False
        End If

        WithCredits = False
        CreditsBF = 0.0
        ToInv = False
        Me.UnusedCreditsTextBox.Text = CreditsBF
        FormatMe(Me.UnusedCreditsTextBox)

    End Sub

    Private Sub ResetProcedure()

        converted = False
        ReceiveItmsfromPO = False

        If Me.DialogJournalEstimateToInvoiceButton.Visible = True Then

            If Me.DialogJournalEstimateToInvoiceButton.Enabled = False Then

                If _TransType = 2 Then 'PO To bill

                    Me.DialogJournalEstimateToInvoiceButton.Enabled = True
                    Me.JounalLabel.Text = "Purchase Order"
                    Me.DialogJournalDeliveredLabel.Visible = True
                    Me.DialogJournalDeliveredCheckBox.Visible = True

                ElseIf _TransType = 7 Then 'Sales Order to Invoice

                    Me.DialogJournalEstimateToInvoiceButton.Enabled = True
                    Me.JounalLabel.Text = "Sales Order"
                    Me.DialogJournalDeliveredLabel.Visible = False
                    Me.DialogJournalDeliveredCheckBox.Visible = False

                ElseIf _TransType = 20 Then 'Quotation to Invoice

                    Me.DialogJournalEstimateToInvoiceButton.Enabled = True
                    Me.JounalLabel.Text = "Quotation"
                    Me.DialogJournalDeliveredLabel.Visible = False
                    Me.DialogJournalDeliveredCheckBox.Visible = False

                End If

            End If
        End If

        Me.DialogJournalBSBindingsource.CancelEdit()
        Me.DialogJournalPLBindingsource.CancelEdit()
        Me.DialogJournalBindingSource.CancelEdit()

        Me.DialogJournalPLBindingsource.DataSource = myGetData("SELECT * FROM JournalPL WHERE JournalID = " & _journalID)
        Me.DialogJournalBSBindingsource.DataSource = myGetData("SELECT * FROM JournalBS WHERE JournalID = " & _journalID)
        Me.DialogJournalBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE JournalID = " & _journalID)

        Me.DialogJournalBindingSource.Filter = "JournalID = " & _journalID
        Me.DialogJournalPLBindingsource.Filter = "JournalID = " & _journalID
        Me.DialogJournalBSBindingsource.Filter = "JournalID = " & _journalID

        If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
        And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then

            'Call procedures
            Call ExpCalculate()
            Call ItemCalculate()
            Call BSTotal()
            Call PLTotal()

            TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
            Me.TotalAmtTextBox.Text = TotalAmt

            Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
            Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

            FormatMe(Me.TotalAmtTextBox)
            Call FormatItemsTab(ItmsTab)
            Call FormatExpTab(ExpTab)

        End If

        Call FormatMe(Me.SourceActBalTextBox)
        Call FormatMe(Me.DestinyActTextBox)
        Call FormatMe(TotalAmtTextBox)

        FormatMe(TotalAmtTextBox)

    End Sub

    ''' <summary>
    ''' Cancel Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogJournalCancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalCancelBtn.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

    ''' <summary>
    '''  Quotation to Invoice Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogJournalEstimateToInvoiceButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalEstimateToInvoiceButton.Click
        ToInv = False
        Dim MyID As Integer = 0

        Me.DialogJournalEstimateToInvoiceButton.Enabled = False

        If _TransType = 2 Then 'PO To bill
            Me.JounalLabel.Text = "Bill"
            Me.DialogJournalDeliveredLabel.Visible = False
            Me.DialogJournalDeliveredCheckBox.Visible = False

        ElseIf _TransType = 7 Then 'Sales Order to Invoice
            Me.JounalLabel.Text = "Invoice"
            Me.DialogJournalDeliveredLabel.Visible = True
            Me.DialogJournalDeliveredCheckBox.Visible = True

            Me.UnusedCreditsLabel.Visible = True
            Me.UnusedCreditsTextBox.Visible = True

            ToInv = True
            MyID = GetCurrentCustomerID()
            Call CustomerCredits(MyID)

        ElseIf _TransType = 20 Then 'Quotation to Invoice
            Me.JounalLabel.Text = "Invoice"
            Me.DialogJournalDeliveredLabel.Visible = True
            Me.DialogJournalDeliveredCheckBox.Visible = True

            Me.UnusedCreditsLabel.Visible = True
            Me.UnusedCreditsTextBox.Visible = True
            ToInv = True
            MyID = GetCurrentCustomerID()
            Call CustomerCredits(MyID)

        End If

    End Sub


    Private Sub DialogJournalAccountEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalAccountEditButton.Click

        If Me.AccountIDComboBox.SelectedIndex = -1 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentAccountID()
            Me.TransAccount = MyID
            Dim MyTax As Integer = 0
            Dim MyRow As MainDataSet.AccountsRow
            MyRow = MyDataSet.Accounts.FindByAccountID(MyID)
            MyTax = MyRow.TaxID

            Call EditRecordMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = MyID
                .TaxID = MyTax
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadAccountsList()

        End If

    End Sub

    ''' <summary>
    ''' Deposited-To Edit Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogJournalDepositedToEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepositedToEditButton.Click


        If Me.DepositedToComboBox.SelectedIndex = -1 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentDepositToID()
            Me.DepositTo = MyID
            Dim MyTax As Integer = 0
            Dim MyRow As MainDataSet.AccountsRow
            MyRow = MyDataSet.Accounts.FindByAccountID(MyID)
            MyTax = MyRow.TaxID

            Call EditRecordMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = MyID
                .TaxID = MyTax
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDepositToList()

        End If

    End Sub

    Private Sub ActsAccountTypeSelection()

        'If _TransType = 1 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 7"
        'ElseIf _TransType = 2 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 8"
        'ElseIf _TransType = 3 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 8"
        'ElseIf _TransType = 4 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 8"
        'ElseIf _TransType = 5 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 7"
        'ElseIf _TransType = 6 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 1 Or AccountTypeID = 2"
        'ElseIf _TransType = 7 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 7"
        'ElseIf _TransType = 8 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 6"
        'ElseIf _TransType = 9 Then

        'ElseIf _TransType = 10 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 6"
        'ElseIf _TransType = 11 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 7"
        'ElseIf _TransType = 12 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 8"
        'ElseIf _TransType = 13 Then

        'ElseIf _TransType = 14 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 6"
        'ElseIf _TransType = 15 Then

        'ElseIf _TransType = 16 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 3 Or AccountTypeID = 4 Or AccountTypeID = 6 Or AccountTypeID = 8"
        'ElseIf _TransType = 17 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 1 Or AccountTypeID = 2"
        'ElseIf _TransType = 18 Then

        'ElseIf _TransType = 19 Then

        'ElseIf _TransType = 20 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 7"
        'ElseIf _TransType = 21 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 6"

        'End If

    End Sub

    Private Sub DepositAccountTypeSelection()

        'If _TransType = 3 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 6"
        'ElseIf _TransType = 5 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 6"
        'ElseIf _TransType = 10 Then
        '    Me.DialogAccountsAccountTypeBindingSource.Filter = "AccountTypeID = 6"
        'ElseIf _TransType = 16 Then
        '    'Me.OtherListsActsAccountTypeBindingSource.Filter = "AccountID = 31"
        'ElseIf _TransType = 17 Then
        '    'Me.OtherListsActsAccountTypeBindingSource.Filter = "AccountID = 31"

        'End If

    End Sub

    Private Sub DialogJournalClassEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalClassEditButton.Click

        If Me.ClassIDComboBox.SelectedIndex = -1 Then

            Call NoRecordMessage()

        Else

            Dim MyID As Integer = GetCurrentClassID()
            Me.ClassofTrans = MyID

            Call EditRecordMessage()

            Dim frm As New ClassOfTransDialog

            With frm

                .DataSource = .MyDataSet
                .ClassID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadClassList()


        End If

    End Sub

    ''' <summary>
    ''' Customer/Supplier Edit Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogJournalCustomerSupplierEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalCustomerSupplierEditButton.Click

        If CustomerIDComboBox.Visible = True Then

            If CustomerIDComboBox.SelectedIndex = -1 Then
                Call NoRecordMessage()
            Else

                If _TransType = 13 Then

                    Dim MyID As Integer = GetCurrentCustomerID()
                    Me.Customer = MyID
                    Dim MyTitle As Integer = 0
                    Dim MyAct As Integer = 0
                    Dim MyRow As MainDataSet.CustomerRow
                    MyRow = MyDataSet.Customer.FindByCustomerID(MyID)
                    If Not MyRow Is Nothing Then
                        MyTitle = MyRow.TitleID
                        MyAct = MyRow.ARID
                    End If

                    Call EditRecordMessage()

                    Dim frm As New EmployeeDialog

                    With frm

                        .DataSource = .MyDataSet
                        .EmployeeID = MyID
                        'reset to NOT Clone, in case clone had been run before
                        .CloneCheckBox.Checked = False

                    End With

                    frm.ShowDialog()
                    frm = Nothing

                    Call LoadCustomerList()

                Else

                    Dim MyID As Integer = GetCurrentCustomerID()
                    Me.Customer = MyID
                    Dim MyTitle As Integer = 0
                    Dim MyAct As Integer = 0
                    Dim MyRow As MainDataSet.CustomerRow
                    MyRow = MyDataSet.Customer.FindByCustomerID(MyID)
                    If Not MyRow Is Nothing Then
                        MyTitle = MyRow.TitleID
                        MyAct = MyRow.ARID
                    End If

                    Call EditRecordMessage()

                    Dim frm As New MemberDialog

                    With frm

                        .DataSource = .MyDataSet
                        .CustomerID = MyID
                        .TitleID = MyTitle
                        .AccountID = MyAct
                        'reset to NOT Clone, in case clone had been run before
                        .CloneCheckBox.Checked = False

                    End With

                    frm.ShowDialog()
                    frm = Nothing

                    Call LoadCustomerList()

                End If

            End If

        ElseIf SupplierIDComboBox.Visible = True Then

            If SupplierIDComboBox.SelectedIndex = -1 Then
                Call NoRecordMessage()
            Else


                Dim MyID As Integer = GetCurrentSupplierID()
                Me.Supplier = MyID
                Dim MyTitle As Integer = 0
                Dim MyAct As Integer = 0
                Dim MyRow As MainDataSet.ProviderRow
                MyRow = MyDataSet.Provider.FindByProviderID(MyID)
                MyTitle = MyRow.TitleID
                MyAct = MyRow.APID

                Call EditRecordMessage()

                Dim frm As New SupplierDialog

                With frm

                    .DataSource = .MyDataSet
                    .SupplierID = MyID
                    .TitleID = MyTitle
                    .AccountID = MyAct
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False

                End With

                frm.ShowDialog()
                frm = Nothing

                Call LoadSupplierList()

            End If

        End If


    End Sub

    '' PL Account Add button
    Private Sub DialogPLAccountAddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogPLAccountAddButton.Click

        Call AddMessage()

        Dim frm As New AccountsDialog

        With frm

            .DataSource = .MyDataSet
            .AccountID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        frm.ShowDialog()
        frm = Nothing

        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

    End Sub

    ''' <summary>
    ''' PL Tax Add Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogPLTaxAddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogPLTaxAddButton.Click

        Call AddMessage()

        Dim frm As New TaxDialog

        With frm

            .DataSource = .MyDataSet
            .TaxID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        frm.ShowDialog()
        frm = Nothing

        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)

    End Sub

    ''' <summary>
    ''' BS Item Add Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogBSItemAddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBSItemAddButton.Click


        Try

            Dim frm As New AdvanceItemSearch
            frm.TransTypeID = _TransType

            frm.ShowDialog()
            frm = Nothing
            Dim MyItemID As Integer = SrchItmID

            If Not SrchComplete Then Exit Sub

            Dim ItmCodeIndex As Integer = Me.JournalBSDataGridItemCode.DisplayIndex
            Dim ItmQuanIndex As Integer = Me.DialogJournalBSDataGridQuan.DisplayIndex
            Dim ItmIDIndex As Integer = Me.DialogJournalBSDataGridItemID.DisplayIndex
            Dim RateIndex As Integer = Me.DialogJournalBSDataGridRate.DisplayIndex
            Dim DescIndex As Integer = Me.DialogJournalBSDataGridDescription.DisplayIndex


            Dim currRowIndx As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Index

            If Me.DialogJournalBSDataGridView.CurrentRow.IsNewRow Then
                If Me.DialogJournalBSDataGridView.AllowUserToAddRows = False Then Me.DialogJournalBSDataGridView.AllowUserToAddRows = True
                '   Me.DialogJournalBSDataGridView.Rows.Add()
                currRowIndx = Me.DialogJournalBSDataGridView.NewRowIndex - 1
            End If

            DialogJournalBSDataGridView.BeginEdit(True)

            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmIDIndex).Value = SrchItmID



            Me.DialogJournalBSDataGridView.Focus()
            '   Call SearchItemCode(, True)
            If DialogJournalBSDataGridView.IsCurrentCellDirty Then
                DialogJournalBSDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
            End If

            'Get the Item Price

            If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value Is DBNull.Value Then
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 1
            End If

            If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value Is Nothing Then
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 1
            End If

            If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 0 Then
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 1
            End If


            Dim MyID As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmIDIndex).Value
            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim myStr As String = "SELECT * FROM Items WHERE ItemID = " & MyID
            rows.CommandText = myStr
            rows.Connection = con
            dr = rows.ExecuteReader()
            Dim ItmTypID As Integer = 0
            Dim Cost As Double = 0.0
            Dim SalePrice As Double = 0.0
            Dim PurchaseDesc As String = ""
            Dim SaleDesc As String = ""

            Do While dr.Read()
                If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
                If Not dr("Cost") Is DBNull.Value Then Cost = dr("Cost")
                If Not dr("SalePrice") Is DBNull.Value Then SalePrice = dr("SalePrice")
                If Not dr("SalesDesc") Is DBNull.Value Then SaleDesc = dr("SalesDesc")
                If Not dr("PurchaseDesc") Is DBNull.Value Then PurchaseDesc = dr("PurchaseDesc")
                Exit Do
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            If con.State = ConnectionState.Open Then con.Close()

            Select Case ItmTypID

            End Select

            If _TableID = 1 Then 'Customer
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = SalePrice
                If ItmTypID <> 6 Then Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.DialogJournalBSDataGridDescription.DisplayIndex).Value = SaleDesc
            Else
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = Cost
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.DialogJournalBSDataGridDescription.DisplayIndex).Value = PurchaseDesc
            End If

            DialogJournalBSDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)


            ' ============ ADD NEW ROW - NO PLACEHOLDER ============
            Dim bs As BindingSource = TryCast(Me.DialogJournalBSDataGridView.DataSource, BindingSource)
            If bs IsNot Nothing Then
                ' Commit any pending edit
                Me.DialogJournalBSDataGridView.EndEdit()

                ' TEMPORARILY disable the placeholder row
                Me.DialogJournalBSDataGridView.AllowUserToAddRows = False

                ' Add new row to the data source
                bs.AddNew()

                ' Set some defaults for the new row
                Dim currentRow As DataRowView = TryCast(bs.Current, DataRowView)
                If currentRow IsNot Nothing Then
                    If _TransType <> 11 And _TransType <> 12 Then
                        currentRow("JournalID") = _journalID
                    End If
                    currentRow("ActivityID") = 1
                    currentRow("LastUpdated") = DateTime.Now
                End If

                ' Position to the new row (now it's the last row since no placeholder)
                bs.Position = bs.Count - 1

                ' Force UI refresh
                Me.DialogJournalBSDataGridView.Refresh()

                ' Position grid selection (last row since no placeholder)
                If Me.DialogJournalBSDataGridView.RowCount > 0 Then
                    Dim targetRowIndex As Integer = Me.DialogJournalBSDataGridView.RowCount - 1
                    Me.DialogJournalBSDataGridView.CurrentCell = Me.DialogJournalBSDataGridView.Rows(targetRowIndex).Cells(ItmIDIndex)
                    Me.DialogJournalBSDataGridView.BeginEdit(True)
                End If

                ' OPTIONAL: Re-enable if you want users to add more rows manually
                ' Me.DialogJournalBSDataGridView.AllowUserToAddRows = True
            End If



            If BSVisible = 1 Then

                If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
            And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then
                    'Call procedures
                    If _journalID = 0 Then
                        ' Call ItemDescription()
                    Else
                        ' Call ItemEditDescription()
                    End If

                    'call Procedure to check the sock
                    Call StockCheck()

                    Call ExpCalculate()
                    Call ItemCalculate()
                    Call BSTotal()
                    Call PLTotal()

                    TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                    Me.TotalAmtTextBox.Text = TotalAmt

                    TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                    Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                    Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                    Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                    FormatMe(Me.TotalAmtTextBox)
                    Call FormatItemsTab(ItmsTab)
                    Call FormatExpTab(ExpTab)

                    MainMDI.StatusLabel.ForeColor = Color.Black
                    MainMDI.StatusLabel.Text = "Ready"

                End If

            End If


            Call GroupItems()

        Catch ex As Exception
            MessageBox.Show("Alert! " & ex.Message)
        End Try



    End Sub

    ''' <summary>
    ''' BS Tax Add Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogBSTaxAddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBSTaxAddButton.Click

        Call AddMessage()

        Dim frm As New TaxDialog

        With frm

            .DataSource = .MyDataSet
            .TaxID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        frm.ShowDialog()
        frm = Nothing
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)

    End Sub

#End Region

#Region "FillBS"


#End Region
#Region "Journal Procedures"

    'Copy times 
    Dim nCopy As Integer = 1
    'number of Start Page 
    Dim sPage As Integer = 1
    'number of End Page 
    Dim ePage As Integer = 3
    'printer name 
    Dim PrinterName As String = ""
    Dim PrintSet As Boolean = False
    Dim SaveSet As Boolean = False
    Dim destinationPath As String = Environment.SpecialFolder.Desktop

    Private Sub PLTotal()

        ''This code loops in the datagridview and picks the 
        ''items ID, goes to the items Table, picks the related Account ID 
        ''and returns it back to the datagridview for before saving.

        Dim rowPLCount As Integer

        If _TransType = 11 Or _TransType = 12 Then
            rowPLCount = Me.DialogJournalPLDataGridView.RowCount
        ElseIf _TransType = 4 And BillfrmPO = True Then
            rowPLCount = Me.DialogJournalPLDataGridView.RowCount
        Else
            rowPLCount = Me.DialogJournalPLDataGridView.RowCount - 1
        End If

        Dim i As Integer = 0
        'Dim rowIndex As Integer = 0
        Dim PLTaxCalc As Double = 0
        Dim PLTotalCalc As Double = 0
        'PL

        Try
            'Looping for the Expense grid
            Do While i < rowPLCount

                Dim calcAmt As Double = 0

                If Me.DialogJournalPLDataGridView(PLdAmt, i).Value Is DBNull.Value Then
                    calcAmt = 0
                Else
                    calcAmt = Me.DialogJournalPLDataGridView(PLdAmt, i).Value
                End If

                PLTaxCalc += Me.DialogJournalPLDataGridView(PLdTAmt, i).Value
                PLTotalCalc += calcAmt

                i += 1
            Loop
        Catch ex As Exception
            MessageBox.Show("Error" & ex.ToString(), "PL")
        End Try

        'Get the total values and assign to the textbox
        PLTaxAmt = PLTaxCalc
        PLTotalAmt = PLTotalCalc

        Dim PLAm As Double = PLTaxAmt + PLTotalAmt
        Me.DialogJournalExpensesTabPage.Text = "Expenses   Kshs " & PLAm

    End Sub

    Private Sub BSTotal()

        ''This code loops in the datagridview and picks the 
        ''items ID, goes to the items Table, picks the related Account ID 
        ''and returns it back to the datagridview for before saving.
        TotalAmt = 0

        Dim rowBSCount As Integer

        If _TransType = 11 Or _TransType = 12 Then
            rowBSCount = Me.DialogJournalBSDataGridView.RowCount
        ElseIf _TransType = 4 And BillfrmPO = True Then
            rowBSCount = Me.DialogJournalBSDataGridView.RowCount
        Else
            rowBSCount = Me.DialogJournalBSDataGridView.RowCount - 1
        End If

        Dim i As Integer = 0
        'Dim rowIndex As Integer = 0

        Dim BSTotalCalc As Double = 0
        Dim BSTaxCalc As Double = 0

        Dim BSTotalCalcNoDisc As Double = 0
        Dim BSTaxCalcNoDisc As Double = 0

        Try
            'Looping for the Items grid
            Do While i < rowBSCount
                Dim ItmRow As MainDataSet.ItemsRow
                Dim ItmTyp As Integer = 0
                Dim ItmID As Integer
                Dim MyGridVal = Me.DialogJournalBSDataGridView(BSdItem, i).Value
                If MyGridVal Is DBNull.Value Or MyGridVal Is Nothing Then

                Else

                    If Me.DialogJournalBSDataGridView(BSdItem, i).Value.ToString() > 0 Then
                        ItmID = Me.DialogJournalBSDataGridView(BSdItem, i).Value
                        ItmRow = Me.MyDataSet.Items.FindByItemID(ItmID)
                        ItmTyp = ItmRow.ItemTypeID

                    End If

                End If

                If Me.DialogJournalBSDataGridView(BSdTAmt, i).Value Is DBNull.Value Or Me.DialogJournalBSDataGridView(BSdTAmt, i).Value Is Nothing Then
                    Me.DialogJournalBSDataGridView(BSdTAmt, i).Value = 0
                End If

                If Me.DialogJournalBSDataGridView(BSdAmt, i).Value Is DBNull.Value Or Me.DialogJournalBSDataGridView(BSdAmt, i).Value Is Nothing Then
                    Me.DialogJournalBSDataGridView(BSdAmt, i).Value = 0
                End If


                If ItmTyp = 4 Then 'Other Charges
                    BSTaxCalc += Me.DialogJournalBSDataGridView(BSdTAmt, i).Value
                    BSTotalCalc += Me.DialogJournalBSDataGridView(BSdAmt, i).Value

                    BSTaxCalcNoDisc += Me.DialogJournalBSDataGridView(BSdTAmt, i).Value
                    BSTotalCalcNoDisc += Me.DialogJournalBSDataGridView(BSdAmt, i).Value

                ElseIf ItmTyp = 5 Or ItmTyp = 6 Then '5:Discount; 6:Payment

                    BSTaxCalc -= Me.DialogJournalBSDataGridView(BSdTAmt, i).Value
                    BSTotalCalc -= Me.DialogJournalBSDataGridView(BSdAmt, i).Value
                ElseIf ItmTyp = 8 Then 'Sub-Total
                ElseIf ItmTyp = 7 Then 'Group

                    BSTaxCalc += Me.DialogJournalBSDataGridView(BSdTAmt, i).Value
                    BSTotalCalc += Me.DialogJournalBSDataGridView(BSdAmt, i).Value

                    BSTaxCalcNoDisc += Me.DialogJournalBSDataGridView(BSdTAmt, i).Value
                    BSTotalCalcNoDisc += Me.DialogJournalBSDataGridView(BSdAmt, i).Value

                Else
                    BSTaxCalc += Me.DialogJournalBSDataGridView(BSdTAmt, i).Value
                    BSTotalCalc += Me.DialogJournalBSDataGridView(BSdAmt, i).Value

                    BSTaxCalcNoDisc += Me.DialogJournalBSDataGridView(BSdTAmt, i).Value
                    BSTotalCalcNoDisc += Me.DialogJournalBSDataGridView(BSdAmt, i).Value

                End If

                i += 1
            Loop

            i = 0

        Catch ex As Exception
            MessageBox.Show("Error" & ex.ToString(), "BS")
        End Try

        'Get the total values and assign to the textbox
        BSTotalAmt = BSTotalCalc
        BSTaxAmt = BSTaxCalc

        BSTotalAmtNoDisc = BSTotalCalcNoDisc
        BSTaxAmtNoDisc = BSTaxCalcNoDisc

        Dim BSAm As Double = BSTaxAmt + BSTotalAmt
        If _TransType = 13 Then
            Me.DialogJournalItemsTabPage.Text = "ContributionType"
        Else
            Me.DialogJournalItemsTabPage.Text = "ContributionType   Kshs " & BSAm
        End If

    End Sub

    Private Sub ItemCalculate()

        Dim rowCount As Integer
        If _TransType = 11 Or _TransType = 12 Then
            rowCount = Me.DialogJournalBSDataGridView.RowCount
        ElseIf _TransType = 4 And BillfrmPO = True Then
            rowCount = Me.DialogJournalBSDataGridView.RowCount
        Else
            rowCount = Me.DialogJournalBSDataGridView.RowCount - 1
        End If

        Dim i As Integer = 0
        Try
            Do While i < rowCount

                TaxAmt = 0
                Amt = 0
                BSTaxRate = 0
                Quan = 0
                Rate = 0

                If Me.DialogJournalBSDataGridView(BSdQuan, i).Value Is DBNull.Value Then
                    Quan = 0
                    Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0.0
                Else
                    Quan = Me.DialogJournalBSDataGridView(BSdQuan, i).Value
                End If

                If Me.DialogJournalBSDataGridView(BSdRate, i).Value Is DBNull.Value Then
                    Me.DialogJournalBSDataGridView(BSdRate, i).Value = 0.0
                    Rate = 0
                Else
                    Rate = DialogJournalBSDataGridView(BSdRate, i).Value
                End If


                Dim itemID As Integer = 0
                Dim itemActID As Integer = 0
                Dim ItmTyp As Integer = 0
                Dim Rte As Double = 0.0
                Dim CostRate As Double = 0.0

                Dim PrevAmt As Double = 0.0
                Dim PrevItmTyp As Integer = 0
                Dim SubTotalAmt As Double = 0.0
                Dim SubTotalTAmt As Double = 0.0
                Dim GrpTotalAmt As Double = 0.0
                Dim GrpTotalTAmt As Double = 0.0

                Dim myItem As MainDataSet.ItemsRow 'Items row

                If Me.DialogJournalBSDataGridView(BSdTAmt, i).Value Is DBNull.Value Or Me.DialogJournalBSDataGridView(BSdTAmt, i).Value Is Nothing Then
                    Me.DialogJournalBSDataGridView(BSdTAmt, i).Value = 0
                End If

                If Me.DialogJournalBSDataGridView(BSdAmt, i).Value Is DBNull.Value Or Me.DialogJournalBSDataGridView(BSdAmt, i).Value Is Nothing Then
                    Me.DialogJournalBSDataGridView(BSdAmt, i).Value = 0
                End If

                'get the AccountID 
                If Me.DialogJournalBSDataGridView(BSdItem, i).Value Is DBNull.Value Or Me.DialogJournalBSDataGridView(BSdItem, i).Value Is Nothing Then
                    Me.DialogJournalBSDataGridView(BSdAct, i).Value = 0
                    Me.DialogJournalBSDataGridView(BSdRecon, i).Value = False
                Else
                    itemID = Me.DialogJournalBSDataGridView(BSdItem, i).Value
                    myItem = MyDataSet.Items.FindByItemID(itemID) 'Find the row
                    itemActID = myItem.IncAcID
                    ItmTyp = myItem.ItemTypeID
                    Rte = myItem.SalePrice

                    'Todo: Hide or show Rate and Amount Text
                    If _TransType = 13 Then
                        CostRate = myItem.Cost
                        Me.DialogJournalBSDataGridView(BSdRate, i).Value = CostRate
                        If ItmTyp = 3 Then
                            Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 1
                            Me.DialogJournalBSDataGridView(BSdQuan, i).ReadOnly = True
                            Me.DialogJournalBSDataGridView(BSdQuan, i).Style.BackColor = Color.Silver

                        Else
                            Me.DialogJournalBSDataGridView(BSdQuan, i).ReadOnly = False
                            Me.DialogJournalBSDataGridView(BSdQuan, i).Style.BackColor = Color.WhiteSmoke
                        End If
                    End If

                    Me.DialogJournalBSDataGridView(BSdAct, i).Value = itemActID
                    Me.DialogJournalBSDataGridView(BSdRecon, i).Value = False

                    If ItmTyp = 4 Or ItmTyp = 5 Then
                        If i = 0 Then 'First row
                            MainMDI.StatusLabel.Text = "Other Charge/Discount should be done on other Items!"
                            PrevAmt = 0.0
                            'Exit Do
                            'Exit Try
                            'Exit Sub

                        ElseIf i > 0 Then
                            Dim j = i
                            Do While j >= 0

                                Dim MyPrevItem As MainDataSet.ItemsRow 'Items row
                                Dim MyPrevItmID As Integer = Me.DialogJournalBSDataGridView(BSdItem, j - 1).Value
                                MyPrevItem = MyDataSet.Items.FindByItemID(MyPrevItmID)
                                Dim MyPrevItmTyp As Integer = MyPrevItem.ItemTypeID

                                If MyPrevItmTyp <> 4 And MyPrevItmTyp <> 5 Then

                                    PrevAmt = Me.DialogJournalBSDataGridView(BSdAmt, j - 1).Value
                                    Me.DialogJournalBSDataGridView(BSdTax, i).Value = Me.DialogJournalBSDataGridView(BSdTax, j - 1).Value
                                    Exit Do
                                Else
                                    PrevAmt = 0.0
                                End If

                                j -= 1

                            Loop

                        End If


                    ElseIf ItmTyp = 7 Then 'Group Item
                        GrpTotalAmt = 0.0
                        GrpTotalTAmt = 0.0

                        Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
                        Dim MyGrpRow As MainDataSet.ItemGroupRow
                        Dim GrpArray As Array = Me.MyDataSet.ItemGroup.Select("GroupID = " & itemID)
                        For Each MyGrpRow In GrpArray

                            Dim grpAmt As Double = 0.0
                            Dim grpTAmt As Double = 0.0
                            Dim ItmInGrpID As Integer = MyGrpRow.itemInGroupID

                            'Get the Item of the Item in the Group
                            Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
                            Dim ItmIngrpRow As MainDataSet.ItemsRow
                            ItmIngrpRow = Me.MyDataSet.Items.FindByItemID(ItmInGrpID)
                            Dim ItmTypInGrp As Integer = ItmIngrpRow.ItemTypeID

                            Dim grpQuan As Double = MyGrpRow.Quantity
                            Dim grpRate As Double = ItmIngrpRow.SalePrice
                            Dim grpTaxID As Integer = MyGrpRow.Tax
                            Dim grpTaxRate As Double = 0.0 '% value
                            'Get the tax Rates
                            Dim grpTaxRow As MainDataSet.TaxCodeRow
                            grpTaxRow = Me.MyDataSet.TaxCode.FindByTaxID(grpTaxID)
                            Dim grpTRate As Double = grpTaxRow.Rate
                            If grpTRate = 0 Then
                                grpTaxRate = 0.0
                            Else
                                grpTaxRate = grpTRate / 100
                            End If
                            grpAmt = grpRate * grpQuan
                            grpTAmt = grpAmt * grpTaxRate

                            'Get the sums
                            GrpTotalAmt += grpAmt
                            GrpTotalTAmt += grpTAmt

                        Next

                        If GrpTotalTAmt > 0 Then
                            Me.DialogJournalBSDataGridView(BSdTax, i).Value = 2
                        Else
                            Me.DialogJournalBSDataGridView(BSdTax, i).Value = 1
                        End If

                    ElseIf ItmTyp = 8 Then 'Sub total
                        If i = 0 Then 'First row
                            SubTotalAmt = 0.0
                            SubTotalTAmt = 0.0
                        Else
                            SubTotalAmt = 0.0
                            SubTotalTAmt = 0.0
                            Dim j = i - 1
                            Do While j >= 0

                                Dim MyPrevItem As MainDataSet.ItemsRow 'Items row
                                Dim MyPrevItmID As Integer = Me.DialogJournalBSDataGridView(BSdItem, j).Value
                                MyPrevItem = MyDataSet.Items.FindByItemID(MyPrevItmID)
                                Dim MyPrevItmTyp As Integer = MyPrevItem.ItemTypeID

                                If MyPrevItmTyp = 8 Then
                                    Exit Do
                                Else
                                    SubTotalAmt += Me.DialogJournalBSDataGridView(BSdAmt, j).Value
                                    SubTotalTAmt += Me.DialogJournalBSDataGridView(BSdTAmt, j).Value
                                End If

                                j -= 1

                            Loop

                        End If

                    End If

                End If

                'get the selected taxcode
                If Me.DialogJournalBSDataGridView(BSdTax, i).Value Is DBNull.Value Then

                    Me.DialogJournalBSDataGridView(BSdTax, i).Value = 1
                    ' TaxRate = Me.ChequeItemDetailsDataGridView(7, rowIndex).Value
                    Dim TaxID = Me.DialogJournalBSDataGridView(BSdTax, i).Value

                    '&&&&&&&&&&&&&&&&&&&&&&&&&&&&&
                    'code to get the tax rate from the database
                    Dim TRate As Double = 0
                    Dim dr As OleDbDataReader

                    If con.State = ConnectionState.Closed Then
                        con.Open() 'Open connection
                    End If

                    Dim TheTax As New OleDbCommand("SELECT Rate FROM TaxCode WHERE TaxID =" & TaxID, con)
                    dr = TheTax.ExecuteReader()
                    'check if there is an existing record

                    Do While dr.Read()
                        If Not dr("Rate") Is DBNull.Value Then TRate = dr("Rate")
                        Exit Do
                    Loop

                    'close the dr
                    dr.Close()
                    con.Close() 'close connection

                    'MessageBox.Show("Tax Rate = " & TRate.ToString())

                    If TRate = 0 Then
                        BSTaxRate = 0
                    Else
                        BSTaxRate = TRate / 100
                    End If
                    '&&&&&&&&&&&&&&&&&&&&&&&&&&&

                ElseIf Me.DialogJournalBSDataGridView(BSdTax, i).Value >= 1 Then

                    Dim TaxID = Me.DialogJournalBSDataGridView(BSdTax, i).Value

                    '&&&&&&&&&&&&&&&&&&&&&&&&&&&&&
                    'code to get the tax rate from the database
                    Dim TRate As Double = 0
                    Dim dr As OleDbDataReader

                    If con.State = ConnectionState.Closed Then
                        con.Open() 'Open connection
                    End If

                    Dim TheTax As New OleDbCommand("SELECT Rate FROM TaxCode WHERE TaxID =" & TaxID, con)
                    dr = TheTax.ExecuteReader()
                    'check if there is an existing record

                    Do While dr.Read()
                        If Not dr("Rate") Is DBNull.Value Then TRate = dr("Rate")
                        Exit Do
                    Loop

                    'close the dr
                    dr.Close()
                    con.Close() 'close connection

                    'MessageBox.Show("Tax Rate = " & TRate.ToString())

                    If TRate = 0 Then
                        BSTaxRate = 0
                    Else
                        BSTaxRate = TRate / 100
                    End If
                    '&&&&&&&&&&&&&&&&&&&&&&&&&&&

                Else
                    BSTaxRate = 0
                End If

                'compute the tax amount and total amount

                If ItmTyp = 4 Then '4:Other Charge;
                    Dim ChrgRate As Double = Rte / 100
                    Amt = PrevAmt * ChrgRate
                    TaxAmt = BSTaxRate * Amt
                    Me.DialogJournalBSDataGridView(BSdRate, i).Value = ChrgRate
                    Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0

                ElseIf ItmTyp = 5 Then ' 5:Discount
                    Dim DiscRate As Double = Rte / 100
                    Amt = PrevAmt * DiscRate
                    TaxAmt = BSTaxRate * Amt
                    Me.DialogJournalBSDataGridView(BSdRate, i).Value = DiscRate
                    Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0

                ElseIf ItmTyp = 6 Then 'Payment

                    If Me.DialogJournalBSDataGridView(BSdAmt, i).Value Is DBNull.Value Then Me.DialogJournalBSDataGridView(BSdAmt, i).Value = 0
                    Amt = Me.DialogJournalBSDataGridView(BSdAmt, i).Value
                    TaxAmt = BSTaxRate * Amt
                    Me.DialogJournalBSDataGridView(BSdRate, i).Value = 0
                    Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0

                ElseIf ItmTyp = 7 Then 'Group
                    Amt = GrpTotalAmt
                    TaxAmt = GrpTotalTAmt
                    Me.DialogJournalBSDataGridView(BSdRate, i).Value = 0
                    Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0

                ElseIf ItmTyp = 8 Then 'Sub-Total
                    Amt = SubTotalAmt
                    TaxAmt = SubTotalTAmt
                    Me.DialogJournalBSDataGridView(BSdRate, i).Value = 0
                    Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0

                Else
                    Amt = Rate * Quan
                    TaxAmt = BSTaxRate * Amt
                End If

                'assign the values to the cells before it's saved
                If ItmTyp = 6 Then
                    Me.DialogJournalBSDataGridView(BSdTAmt, i).Value = TaxAmt
                    Me.DialogJournalBSDataGridView(BSdAmt, i).Value = Amt
                Else
                    Me.DialogJournalBSDataGridView(BSdAmt, i).Value = Amt
                    Me.DialogJournalBSDataGridView(BSdTAmt, i).Value = TaxAmt
                End If

                i += 1
            Loop

        Catch ex As Exception
            'MessageBox.Show("Error Item Calculate" & ex.Message)
        End Try

    End Sub

    Private Sub ExpCalculate()

        Dim rowActCount As Integer

        If _TransType = 11 Or _TransType = 12 Then
            rowActCount = Me.DialogJournalPLDataGridView.RowCount
        ElseIf _TransType = 4 And BillfrmPO = True Then
            rowActCount = Me.DialogJournalPLDataGridView.RowCount
        Else
            rowActCount = Me.DialogJournalPLDataGridView.RowCount - 1
        End If


        Dim i As Integer = 0

        Try
            Do While i < rowActCount
                PLAmt = 0
                PLTaxRate = 0
                TaxAmt = 0

                If Me.DialogJournalPLDataGridView(PLdAmt, i).Value Is DBNull.Value Then
                    PLAmt = 0
                    'Me.InvoiceDetailsDataGridView.CurrentRow.Cells(4).Value = 0
                Else
                    PLAmt = Me.DialogJournalPLDataGridView(PLdAmt, i).Value
                End If

                'get the selected taxcode
                If Me.DialogJournalPLDataGridView(PLdTax, i).Value Is DBNull.Value Then

                    Me.DialogJournalPLDataGridView(PLdTax, i).Value = 1

                    'ExpTaxRate = Me.ChequeActDetailsDataGridView(5, rowActIndex).Value

                    Dim TaxID = Me.DialogJournalPLDataGridView(PLdTax, i).Value

                    '&&&&&&&&&&&&&&&&&&&&&&&&&&&&&
                    'code to get the tax rate from the database
                    Dim TRate As Double = 0
                    Dim dr As OleDbDataReader

                    If con.State = ConnectionState.Closed Then
                        con.Open() 'Open connection
                    End If

                    Dim TheTax As New OleDbCommand("SELECT Rate FROM TaxCode WHERE TaxID =" & TaxID, con)
                    dr = TheTax.ExecuteReader()
                    'check if there is an existing record

                    Do While dr.Read()
                        If Not dr("Rate") Is DBNull.Value Then TRate = dr("Rate")
                        Exit Do
                    Loop

                    'close the dr
                    dr.Close()
                    con.Close() 'close connection

                    'MessageBox.Show("Tax Rate = " & TRate.ToString())

                    If TRate = 0 Then
                        PLTaxRate = 0
                    Else
                        PLTaxRate = TRate / 100
                    End If
                    '&&&&&&&&&&&&&&&&&&&&&&&&&&&

                    'get the taxID selected
                ElseIf Me.DialogJournalPLDataGridView(PLdTax, i).Value >= 1 Then

                    Dim TaxID = Me.DialogJournalPLDataGridView(PLdTax, i).Value

                    '&&&&&&&&&&&&&&&&&&&&&&&&&&&&&
                    'code to get the tax rate from the database
                    Dim TRate As Double = 0
                    Dim dr As OleDbDataReader

                    If con.State = ConnectionState.Closed Then
                        con.Open() 'Open connection
                    End If

                    Dim TheTax As New OleDbCommand("SELECT Rate FROM TaxCode WHERE TaxID =" & TaxID, con)
                    dr = TheTax.ExecuteReader()
                    'check if there is an existing record

                    Do While dr.Read()
                        If Not dr("Rate") Is DBNull.Value Then TRate = dr("Rate")
                        Exit Do
                    Loop

                    'close the dr
                    dr.Close()
                    con.Close() 'close connection

                    'MessageBox.Show("Tax Rate = " & TRate.ToString())
                    '&&&&&&&&&&&&&&&&&&&&&&&&&&&

                    If TRate = 0 Then
                        PLTaxRate = 0
                    Else
                        PLTaxRate = TRate / 100
                    End If

                Else
                    PLTaxRate = 0
                End If

                'compute the tax amount and total amount
                TaxAmt = PLTaxRate * PLAmt

                'assign the values to the cells before it saved
                Me.DialogJournalPLDataGridView(PLdTAmt, i).Value = TaxAmt
                Me.DialogJournalPLDataGridView(PLdRecon, i).Value = False

                i += 1
            Loop
        Catch ex As Exception

            MessageBox.Show("Error", "Exp Calculate" & ex.Message)

        End Try

    End Sub

    Private Sub ProcedureGroup()

        If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
          And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then

            'Call procedures
            Call ExpCalculate()
            Call ItemCalculate()
            Call BSTotal()
            Call PLTotal()

            TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
            Me.TotalAmtTextBox.Text = TotalAmt

            Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
            Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

            FormatMe(Me.TotalAmtTextBox)
            Call FormatItemsTab(ItmsTab)
            Call FormatExpTab(ExpTab)

        End If

    End Sub

    Private Function GetJournalClass(ByVal MyID As Integer) As Integer

        Dim MyClsID As Integer = 0
        Dim dr As OleDbDataReader
        If con.State = ConnectionState.Closed Then con.Open()
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim Rows As New OleDbCommand("SELECT ClassID FROM Journal  WHERE JournalID = " & MyID, NewCon)

        dr = Rows.ExecuteReader
        Do While dr.Read
            If Not dr("ClassID") Is DBNull.Value Then MyClsID = dr("ClassID")
            Exit Do
        Loop
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return MyClsID

    End Function

    Private Sub GetMyCurrenyIDs()

        If _TransType = 3 Then
            myComboTableName = f.SelectedTable(Me.SupplierIDComboBox)

            Select Case myComboTableName

                Case "Customer"
                    _TableID = 1
                    valCustomerID = f.SelectedID(Me.SupplierIDComboBox)

                Case "Member"
                    _TableID = 1
                    valCustomerID = f.SelectedID(Me.SupplierIDComboBox)

                Case "Other"
                    _TableID = 9
                    valPayeeID = f.SelectedID(Me.SupplierIDComboBox)

                Case "Employee"
                    _TableID = 2

                    valSupplierID = f.SelectedID(Me.SupplierIDComboBox)

                Case "Supplier"
                    _TableID = 2

                    valSupplierID = f.SelectedID(Me.SupplierIDComboBox)
            End Select




        ElseIf _TransType = 5 Then
            myComboTableName = f.SelectedTable(Me.CustomerIDComboBox)

            Select Case myComboTableName

                Case "Customer"
                    _TableID = 1
                    valCustomerID = f.SelectedID(Me.CustomerIDComboBox)

                Case "Member"
                    _TableID = 1
                    valCustomerID = f.SelectedID(Me.CustomerIDComboBox)

                Case "Other"
                    _TableID = 9
                    valPayeeID = f.SelectedID(Me.CustomerIDComboBox)

                Case "Employee"
                    _TableID = 2

                    valSupplierID = f.SelectedID(Me.CustomerIDComboBox)

                Case "Supplier"
                    _TableID = 2

                    valSupplierID = f.SelectedID(Me.CustomerIDComboBox)

            End Select


        End If

        valClassID = 0
        Dim JID As Integer = 0

        Select Case _TransType

            Case 1, 2, 8, 14, 21
                If Me.ClassIDComboBox.SelectedIndex > -1 And Me.ClassIDComboBox.SelectedIndex < Classcount Then
                    valClassID = GetCurrentClassID()
                End If

            Case 4, 6

                If Me.ClassIDComboBox.Visible Then
                    If Me.ClassIDComboBox.SelectedIndex > -1 And Me.ClassIDComboBox.SelectedIndex < Classcount Then
                        valClassID = GetCurrentClassID()
                    End If
                Else
                    If Me.InvSaleNoComboBox.SelectedIndex > -1 Then
                        JID = GetCurrentJournalID()
                    End If
                    valClassID = GetJournalClass(JID)
                End If

            Case 11, 12

                If Me.InvSaleNoComboBox.SelectedIndex > -1 Then
                    JID = GetCurrentJournalID()
                End If
                valClassID = GetJournalClass(JID)

        End Select

        If Me.PymtMethodIDComboBox.SelectedIndex > -1 And Me.PymtMethodIDComboBox.SelectedIndex < Pymtcount Then
            valPymtID = GetCurrentPymtMethodID()
        End If

        If Me.DepositedToComboBox.SelectedIndex > -1 And Me.DepositedToComboBox.SelectedIndex < DepositTocount Then
            valDepositToID = GetCurrentDepositToID()
        End If

        If _TransType = 13 Then 'Stock Issuance
            valAccountID = 48 'Stock on Loan Account ID
        Else
            If Me.AccountIDComboBox.SelectedIndex > -1 And Me.AccountIDComboBox.SelectedIndex < Accountcount Then
                valAccountID = GetCurrentAccountID()
            End If
        End If

    End Sub

    Private Sub GetCurrentIDs()

        'If Me.ClassIDComboBox.SelectedIndex > -1 And Me.ClassIDComboBox.SelectedIndex < Classcount Then
        '    valClassID = GetCurrentClassID()
        'End If

        valClassID = 0
        Dim JID As Integer = 0

        Select Case _TransType

            Case 1, 2, 8, 14, 21
                If Me.ClassIDComboBox.SelectedIndex > -1 And Me.ClassIDComboBox.SelectedIndex < Classcount Then
                    valClassID = GetCurrentClassID()
                End If

            Case 4, 6

                If Me.ClassIDComboBox.Visible Then
                    If Me.ClassIDComboBox.SelectedIndex > -1 And Me.ClassIDComboBox.SelectedIndex < Classcount Then
                        valClassID = GetCurrentClassID()
                    End If
                Else
                    If Me.InvSaleNoComboBox.SelectedIndex > -1 Then
                        JID = GetCurrentJournalID()
                    End If
                    valClassID = GetJournalClass(JID)
                End If

            Case 11, 12

                If Me.InvSaleNoComboBox.SelectedIndex > -1 Then
                    JID = GetCurrentJournalID()
                End If
                valClassID = GetJournalClass(JID)

        End Select

        If Me.PymtMethodIDComboBox.SelectedIndex > -1 And Me.PymtMethodIDComboBox.SelectedIndex < Pymtcount Then
            valPymtID = GetCurrentPymtMethodID()
        End If

        If Me.DepositedToComboBox.SelectedIndex > -1 And Me.DepositedToComboBox.SelectedIndex < DepositTocount Then
            valDepositToID = GetCurrentDepositToID()
        End If

        If Me.CustomerIDComboBox.SelectedIndex > -1 And Me.CustomerIDComboBox.SelectedIndex < Customercount Then
            valCustomerID = GetCurrentCustomerID()
        End If

        If Me.SupplierIDComboBox.SelectedIndex > -1 And Me.SupplierIDComboBox.SelectedIndex < Suppliercount Then
            valSupplierID = GetCurrentSupplierID()
        End If

        If _TransType = 13 Then 'Stock Issuance
            valAccountID = 48 'Stock on Loan Account ID
        Else
            If Me.AccountIDComboBox.SelectedIndex > -1 And Me.AccountIDComboBox.SelectedIndex < Accountcount Then
                valAccountID = GetCurrentAccountID()
            End If
        End If

        If Me.PayeeIDComboBox.SelectedIndex > -1 And Me.PayeeIDComboBox.SelectedIndex < Payeecount Then
            valPayeeID = GetCurrentPayeeID()
        End If

    End Sub

    Private Sub SaveOtherFamilyMembers(ByVal MyID As Integer, ByVal PJournalID As Integer)

        If con.State = ConnectionState.Closed Then con.Open()
        Dim Rows As New OleDbCommand
        Dim str As String = ""
        Dim i As Integer = 0
        Dim rws As Integer = Me.OtherFamilyMembersDataGridView.RowCount - 1
        Dim ID As Integer = 0
        Dim OtherMemberID As Integer = 0
        Dim Rlship As String = ""
        Dim isOtherMemFound As Boolean = False
        If rws > 0 Then isOtherMemFound = True

        If rws = 0 Then rws = 1

        'Delete the Current Details to Allow new list
        Dim DelRows As New OleDbCommand
        Dim DelStr As String = "DELETE * FROM OtherFamilyMembersJournal WHERE MemberID = " & MyID & " And JournalID = " & PJournalID
        DelRows.CommandText = DelStr
        DelRows.Connection = con
        Dim mks As Integer = DelRows.ExecuteNonQuery()

        If _TransType = 11 Then


            Exit Sub
        End If
        Do While i < rws

            If isOtherMemFound Then

                ID = 0
                OtherMemberID = Me.OtherFamilyMembersDataGridView(Me.dgvOtherMemberID.DisplayIndex, i).Value
                Rlship = Me.OtherFamilyMembersDataGridView(Me.dgvRelationship.DisplayIndex, i).Value
                Dim Exist As Boolean = False

                If Not Exist Then
                    str = "INSERT INTO OtherFamilyMembersJournal (" & _
                                                     "MemberID, " & _
                                                     "OtherMemberID, " & _
                                                     "JournalID, " & _
                                                     "Relationship, " & _
                                                     "LastUpdated)" & _
                                                     " VALUES (" & MyID & ", " & _
                                                     OtherMemberID & ", " & _
                                                     PJournalID & ", """ & _
                                                     Rlship & """, '" & _
                                                     Date.Now() & "')"
                Else
                    str = "UPDATE OtherFamilyMembersJournal SET MemberID = " & MyID & _
                                                                     ", OtherMemberID = " & OtherMemberID & _
                                                                     ", JournalID = " & PJournalID & _
                                                                     ", Relationship = """ & Rlship & _
                                                                     """, LastUpdated = '" & Date.Now() & _
                                                                     "' WHERE (ID = " & ID & ")"
                End If

                Rows.CommandText = str
                Rows.Connection = con
                Rows.ExecuteNonQuery()

                Rows.Dispose()
                i += 1



            Else
                ID = 0
                OtherMemberID = valCustomerID
                Rlship = "Individual"
                Dim Exist As Boolean = False

                If Not Exist Then
                    str = "INSERT INTO OtherFamilyMembersJournal (" & _
                                                     "MemberID, " & _
                                                     "OtherMemberID, " & _
                                                     "JournalID, " & _
                                                     "Relationship, " & _
                                                     "LastUpdated)" & _
                                                     " VALUES (" & valCustomerID & ", " & _
                                                     valCustomerID & ", " & _
                                                     PJournalID & ", """ & _
                                                     Rlship & """, '" & _
                                                     Date.Now() & "')"
                Else
                    str = "UPDATE OtherFamilyMembersJournal SET MemberID = " & MyID & _
                                                                     ", OtherMemberID = " & OtherMemberID & _
                                                                     ", JournalID = " & OtherMemberID & _
                                                                     ", Relationship = """ & Rlship & _
                                                                     """, LastUpdated = '" & Date.Now() & _
                                                                     "' WHERE (ID = " & ID & ")"
                End If

                Rows.CommandText = str
                Rows.Connection = con
                Rows.ExecuteNonQuery()

                Rows.Dispose()
                i += 1
            End If

        Loop

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Sub MainSaveJournal()

        Dim MyMemoVal As String = ""
        Dim PostedAmt As Double = 0.0
        IsMemorised = IsMemo

        Dim myActivity As Integer = 1

        MyPaid = False

        MyReturnedID = 0

        If Me.InvSaleNoComboBox.Visible = True And Me.InvSaleNoComboBox.SelectedIndex > -1 Then
            MyReturnedID = GetCurrentJournalID()
        End If

        If _journalID > 0 Then

            If _TransType = 11 Or _TransType = 12 Then 'CrMemo, DrMemo

                Dim NewCon As New OleDbConnection(GetConString)
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()
                Dim dr As OleDbDataReader = Nothing

                Try
                    Dim myRows As New OleDbCommand
                    Dim Query As String = ""

                    Query = "SELECT TotalAmt FROM Journal WHERE JournalID = " & _journalID

                    myRows.CommandText = Query
                    myRows.Connection = NewCon
                    dr = myRows.ExecuteReader()

                    'Get the Pending Commissions and Remit Dues
                    Do While dr.Read()
                        If Not dr("TotalAmt") Is DBNull.Value Then MyPrevCredits = dr("TotalAmt")
                        Exit Do
                    Loop

                Catch ex As Exception

                End Try

                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                If NewCon.State = ConnectionState.Open Then NewCon.Close()

            End If

        End If

        'Incase the row has been Deleted, then Reset the Stock Items Table
        If _journalID > 0 And Me.CloneCheckBox.Checked = False Then

            ''Update the row in the Database Before Saving
            'Me.JournalPLTableAdapter.Update(Me.MyDataSet.JournalPL)
            'Me.JournalBSTableAdapter.Update(Me.MyDataSet.JournalBS)
            'Me.StockTableAdapter.Update(Me.MyDataSet.Stock)

        End If

        JNewID = Val(Me.JournalIDTextBox.Text)
        JNewNo = Me.JournalNoTextBox.Text

        'Call procedure to get IDs
        'Check if AccID 53/54
        Dim myAccID As Integer = GetCurrentAccountID()

        If myAccID = 53 Or myAccID = 54 Then
            Call GetMyCurrenyIDs()
        Else
            Call GetCurrentIDs()
        End If

        'Reset flags to check whether the PL and BS Grids have data
        bsGridActive = False
        plGridActive = False

        Dim taxID As Integer = 0

        'Get the Delivery Notification
        Delivered = Me.DialogJournalDeliveredCheckBox.Checked

        If _TransType = 21 Then 'Cheque

            Dim myPayee As String = Me.PayeeIDComboBox.Text
            Dim len As Integer = myPayee.Length
            Dim pos As Integer = myPayee.IndexOf("-") + 2
            Dim ext As String = myPayee.Substring(pos, len - pos)

            If ext = "Customer" Then
                _TableID = 1
                valCustomerID = GetCurrentPayeeID()
            ElseIf ext = "Supplier" Then
                _TableID = 2
                valSupplierID = GetCurrentPayeeID()
            ElseIf ext = "Tenant" Then
                _TableID = 3
                valCustomerID = GetCurrentPayeeID()
            ElseIf ext = "Landlord" Then
                _TableID = 4
                valPayeeID = GetCurrentPayeeID()
            ElseIf ext = "Staff" Then
                _TableID = 8
                valPayeeID = GetCurrentPayeeID()
            ElseIf ext = "Other" Then
                _TableID = 9
                valPayeeID = GetCurrentPayeeID()
            End If

        End If

        If _TransType = 13 Then
            _TableID = 8
            valPayeeID = valCustomerID
        End If

        If _TransType = 6 Then

            Delivered = True

            If _journalID = 0 Then

                If ReceiveItmsfromPO = True Then

                    _journalID = GetCurrentJournalID()
                    _TransType = 2

                End If

            End If

        End If

        If _TransType = 11 Or _TransType = 12 Then
            rowBSCount = Me.DialogJournalBSDataGridView.RowCount
            rowPLCount = Me.DialogJournalPLDataGridView.RowCount
        ElseIf _TransType = 4 And BillfrmPO = True Then
            rowBSCount = Me.DialogJournalBSDataGridView.RowCount
            rowPLCount = Me.DialogJournalPLDataGridView.RowCount
        Else
            rowBSCount = Me.DialogJournalBSDataGridView.RowCount - 1
            rowPLCount = Me.DialogJournalPLDataGridView.RowCount - 1

        End If

        colPLCount = Me.DialogJournalPLDataGridView.ColumnCount - 1
        colBSCount = Me.DialogJournalBSDataGridView.ColumnCount - 1

        If Not IsNumeric(Me.TotalAmtTextBox.Text) Then Me.TotalAmtTextBox.Text = 0
        Dim OrgAmt As Double = CDec(Me.TotalAmtTextBox.Text)

        If Me.InKindCheckBox.Checked Then

            If _TransType = 5 Or _TransType = 3 Then
                '5=Receive Payment; 3=Make Payment; 10=; 16=Capitalisation; 17=Amortisation
                'Call procedures
                Call ExpCalculate()
                Call ItemCalculate()
                Call BSTotal()
                Call PLTotal()

                TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                Me.TotalAmtTextBox.Text = TotalAmt

                TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                If _TransType = 13 Then
                    Me.InKindItemsTab.Text = "ContributionType"
                Else
                    Me.InKindItemsTab.Text = "ContributionType   Kshs " & BSTotalAmt + BSTaxAmt
                End If
                Me.InKindServicesTab.Text = "Expenses   Kshs " & PLTotalAmt + PLTaxAmt

            End If


        Else
            If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
                           And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then
                '5=Receive Payment; 3=Make Payment; 10=; 16=Capitalisation; 17=Amortisation
                'Call procedures
                Call ExpCalculate()
                Call ItemCalculate()
                Call BSTotal()
                Call PLTotal()

                TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                Me.TotalAmtTextBox.Text = TotalAmt

                TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                If _TransType = 13 Then
                    Me.DialogJournalItemsTabPage.Text = "ContributionType"
                Else
                    Me.DialogJournalItemsTabPage.Text = "ContributionType   Kshs " & BSTotalAmt + BSTaxAmt
                End If
                Me.DialogJournalExpensesTabPage.Text = "Expenses   Kshs " & PLTotalAmt + PLTaxAmt

            End If
        End If

        'calculation on Receive & Make Payment
        If _TransType = 5 Then
            Call RcvPymtCalculate()
        ElseIf _TransType = 3 Then
            Call BillPymtCalculate()
        ElseIf _TransType = 22 Then
            Call MakeRefundCalculate()
        ElseIf _TransType = 23 Then
            Call RcvRefundCalculate()
        End If

        If Me.DiscountedAmtTextBox.Text = "" Then
            Me.DiscountedAmtTextBox.Text = 0
        End If
        PostedAmt = CDec(Me.DiscountedAmtTextBox.Text)

        Try

            'Check whether the PL grid has contents before populating them to the array
            Dim rwsp As Integer
            If _TransType = 11 Or _TransType = 12 Then
                rwsp = 0
            ElseIf _TransType = 4 And BillfrmPO = True Then
                rwsp = 0
            Else
                rwsp = 1
            End If

            'ADDED CODE
            If Me.InKindCheckBox.Checked Then
                If _TransType = 5 Then
                    ExpTab = True
                End If
            End If

            If Me.DialogJournalPLDataGridView.RowCount > rwsp And ExpTab Then

                plGridActive = True

                'Declare the Variables for the array
                Dim countPLCols As Integer = 0
                Dim countPLRows As Integer = 0
                Dim j As Integer = 0

                If _TransType = 11 Or _TransType = 12 Then
                    countPLRows = Me.DialogJournalPLDataGridView.RowCount
                ElseIf _TransType = 4 And BillfrmPO = True Then
                    countPLRows = Me.DialogJournalPLDataGridView.RowCount
                Else
                    countPLRows = Me.DialogJournalPLDataGridView.RowCount - 1
                End If

                countPLCols = Me.DialogJournalPLDataGridView.ColumnCount

                'Re dimension the PL Clone array and populate for grid clone
                ReDim PLCloneArray(countPLRows - 1, countPLCols)

                'Loop for the rows
                For plr = 0 To countPLRows - 1

                    'Loop for the columns
                    For plc = 0 To countPLCols - 1

                        If plc = 3 Then
                            If Me.DialogJournalPLDataGridView(plc, j).Value Is DBNull.Value Then Me.DialogJournalPLDataGridView(plc, j).Value = ""
                            If Me.DialogJournalPLDataGridView(plc, j).Value Is Nothing Then Me.DialogJournalPLDataGridView(plc, j).Value = ""
                        End If

                        If plc = 1 Then
                            PLCloneArray(plr, plc) = _journalID
                        Else
                            'Assign the values from the Grid to the Array
                            PLCloneArray(plr, plc) = Me.DialogJournalPLDataGridView(plc, j).Value
                        End If

                    Next
                    'Move to the next row of the Grid
                    j += 1
                Next

            Else
                plGridActive = False
            End If


            'Check whether the BS grid has contents before populating them to the array
            Dim rwsb As Integer
            If _TransType = 11 Or _TransType = 12 Then
                rwsb = 0
            ElseIf _TransType = 4 And BillfrmPO = True Then
                rwsb = 0
            Else
                rwsb = 1
            End If

            'Added

            If Me.InKindCheckBox.Checked Then
                If _TransType = 5 Or _TransType = 3 Then
                    ItmTab = True
                End If
            End If

            If Me.DialogJournalBSDataGridView.RowCount > rwsb And ItmTab Then

                bsGridActive = True

                'Re dimension the BS Clone array and populate for grid clone
                Dim countBSCols As Integer = 0

                Dim countBSRows As Integer = 0

                Dim j As Integer = 0

                countBSCols = Me.DialogJournalBSDataGridView.ColumnCount
                If _TransType = 11 Or _TransType = 12 Then
                    countBSRows = Me.DialogJournalBSDataGridView.RowCount
                ElseIf _TransType = 4 And BillfrmPO = True Then
                    countBSRows = Me.DialogJournalBSDataGridView.RowCount
                Else
                    countBSRows = Me.DialogJournalBSDataGridView.RowCount - 1
                End If


                ReDim BSCloneArray(countBSRows - 1, countBSCols)
                'Loop for the rows
                For bsr = 0 To countBSRows - 1

                    'Loop for the colums
                    For bsc = 0 To countBSCols - 1

                        If bsc = 2 Or bsc = 4 Then
                            If Me.DialogJournalBSDataGridView(bsc, j).Value Is DBNull.Value Then Me.DialogJournalBSDataGridView(bsc, j).Value = ""
                            If Me.DialogJournalBSDataGridView(bsc, j).Value Is Nothing Then Me.DialogJournalBSDataGridView(bsc, j).Value = ""
                        End If

                        If bsc = 1 Then
                            BSCloneArray(bsr, bsc) = _journalID

                        ElseIf bsc = 0 Then
                            If _TransType = 11 Or _TransType = 12 Then
                                If _journalID = 0 Then
                                    BSCloneArray(bsr, bsc) = 0
                                Else
                                    BSCloneArray(bsr, bsc) = Me.DialogJournalBSDataGridView(bsc, j).Value
                                End If
                                'ElseIf _TransType = 4 And BillfrmPO Then
                                '    BSCloneArray(bsr, bsc) = 0
                            Else
                                BSCloneArray(bsr, bsc) = Me.DialogJournalBSDataGridView(bsc, j).Value
                            End If
                            'Assign the values from the Grid to the array
                        Else
                            BSCloneArray(bsr, bsc) = Me.DialogJournalBSDataGridView(bsc, j).Value
                        End If

                    Next
                    'Move to the next row of the Grid
                    j += 1
                Next

            Else
                bsGridActive = False
            End If


            If _TransType = 4 Then

                Delivered = True
                _journalID = MyReturnedID
                If _journalID > 0 Then
                    _TransType = ItmTransType
                Else
                    _TransType = 2
                    PO4Bill = True
                End If
                Me.DialogJournalBillRecdCheckBox.Enabled = True
                Me.DialogJournalBillRecdCheckBox.Checked = True

            End If

            If _TransType = 1 And converted = True Then
                convertedID = _journalID
                JournalID = 0 'Reset it to 0 (new Invoice)
            End If

        Catch ex As Exception
            MessageBox.Show("Error Saving Record!! " & ex.ToString(), "Error!!")
            Exit Sub
            Exit Try
        End Try


        If Me.CloneCheckBox.Checked = True Or _journalID = 0 Then

            'this is a clone
            _journalID = 0

        End If



        FormatMe(Me.TotalAmtTextBox)

        'get a new instance of the 'TypedDataSet'
        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset
        With m_TypedDataSet

            Try

                'assign control values to the property methods
                'collect Values for bill saving fast
                bAccountID = valAccountID
                bClassID = valClassID
                bSupplierID = valSupplierID

                bTotalAmt = CDec(Me.TotalAmtTextBox.Text)
                bAddress = Me.DialogJournalAddressTextBox.Text
                bDelivered = Delivered
                bPONo = Me.JournalNoTextBox.Text
                bAmtDue = CDec(Me.TotalAmtTextBox.Text)
                bMemo = "Bill on " & Me.JournalNoTextBox.Text
                bRefNo = "Bill "
                bPOID = 0

                JournDate = Me.DialogJournalDatedDateTimePicker.Value
                .Dated = Me.DialogJournalDatedDateTimePicker.Value
                JournNo = Me.JournalNoTextBox.Text
                .JournalNo = Me.JournalNoTextBox.Text
                .TransTypeID = _TransType
                .StaffID = LoginStaffID
                .FYClosed = False
                .ExchangeRate = ExRate
                .Opening = False


                'Send Activity
                ' myActivity = BSCloneArray(bsr, 14)

                .ActivityID = myActivity

                If Me.DialogJournalDateDueDateTimePicker.Visible = True Then
                    .DateDue = Date.Now()
                Else
                    .DateDue = Me.DialogJournalDateDueDateTimePicker.Value
                End If

                Select Case _TableID

                    Case 1 'Customer
                        .CustomerID = valCustomerID
                        .SupplierID = 0
                        .NameID = valCustomerID
                        .TableName = "Customer"
                        .TableID = 1 'customer
                        JournTableID = 1 'customer
                        JournNameID = valCustomerID
                        JournTableName = "Customer"

                    Case 2 'Supplier
                        .SupplierID = valSupplierID
                        .CustomerID = 0
                        .NameID = valSupplierID
                        .TableName = "Supplier"
                        .TableID = 2 'supplier
                        JournTableID = 2 'supplier
                        JournNameID = valSupplierID
                        JournTableName = "Supplier"

                    Case 8 'Staff
                        .SupplierID = 0
                        .CustomerID = 0
                        .NameID = valPayeeID
                        .TableName = "Staff"
                        .TableID = 8 'Staff
                        JournTableID = 8 'Staff
                        JournNameID = valPayeeID
                        JournTableName = "Staff"

                    Case 9 'Other
                        .SupplierID = 0
                        .CustomerID = 0
                        .NameID = valPayeeID
                        .TableName = "Other"
                        .TableID = 9 'Other
                        JournTableID = 9 'Other
                        JournNameID = valPayeeID
                        JournTableName = "Other"

                    Case Else
                        .SupplierID = 0
                        .CustomerID = 0
                        .NameID = valPayeeID
                        .TableName = "Company"
                        .TableID = 0 'Company
                        JournTableID = 0 'Company
                        JournNameID = valPayeeID
                        JournTableName = "Company"

                End Select

                'set the transaction class
                .ClassID = valClassID

                .PymtMethodID = valPymtID

                .Address = Me.DialogJournalAddressTextBox.Text

                If Me.DialogJournalMemoTextBox.Text Is Nothing Then Me.DialogJournalMemoTextBox.Text = ""

                If _TransType = 1 Then 'Invoice
                    If Me.DialogJournalMemoTextBox.Visible And Me.DialogJournalMemoTextBox.Text <> "" Then
                        .Memo = Me.DialogJournalMemoTextBox.Text
                    Else
                        .Memo = "Invoice "
                    End If
                ElseIf _TransType = 2 Then 'PO
                    If Me.DialogJournalMemoTextBox.Visible And Me.DialogJournalMemoTextBox.Text <> "" Then
                        .Memo = Me.DialogJournalMemoTextBox.Text
                    Else
                        .Memo = "Purchase Order "
                    End If
                ElseIf _TransType = 3 Then 'Making Payment


                    If Me.InKindCheckBox.Checked Then
                        If valAccountID = 54 Then
                            .Memo = "In Kind Issuance"
                        Else
                            If Me.DialogJournalMemoTextBox.Visible And Me.DialogJournalMemoTextBox.Text <> "" Then
                                .Memo = Me.DialogJournalMemoTextBox.Text & "(In Kind Payment)"
                            Else
                                .Memo = "Payment of bill (In Kind Payment)"
                            End If
                        End If

                    Else
                        If Me.DialogJournalMemoTextBox.Visible And Me.DialogJournalMemoTextBox.Text <> "" Then
                            .Memo = Me.DialogJournalMemoTextBox.Text
                        Else
                            .Memo = "Payment of bill "
                        End If
                    End If

                ElseIf _TransType = 5 Then 'Receive Payment

                    If Me.InKindCheckBox.Checked Then

                        If valAccountID = 53 Then
                            .Memo = "In Kind Donation"
                        Else

                            If Me.DialogJournalMemoTextBox.Visible And Me.DialogJournalMemoTextBox.Text <> "" Then
                                .Memo = Me.DialogJournalMemoTextBox.Text & "In Kind Receipt"
                            Else
                                .Memo = "Receipt of Payment (In Kind Receipt) "
                            End If
                        End If
                    Else
                        If Me.DialogJournalCustMsgTextBox.Visible And Me.DialogJournalCustMsgTextBox.Text <> "" Then
                            .Memo = Me.DialogJournalCustMsgTextBox.Text
                        Else
                            .Memo = "Receipt of Payment "
                        End If
                    End If

                ElseIf _TransType = 6 Then 'Item Receipt
                    If Me.DialogJournalMemoTextBox.Visible And Me.DialogJournalMemoTextBox.Text <> "" Then
                        .Memo = Me.DialogJournalMemoTextBox.Text
                    Else
                        .Memo = "Item Receipt "
                    End If
                ElseIf _TransType = 8 Then 'Direct Receipt
                    If Me.DialogJournalMemoTextBox.Visible And Me.DialogJournalMemoTextBox.Text <> "" Then
                        .Memo = Me.DialogJournalMemoTextBox.Text
                    Else
                        .Memo = "Direct Receipt "
                    End If
                ElseIf _TransType = 10 Then 'Credit Transfer
                    If Me.TransferMemoTextBox.Visible And Me.TransferMemoTextBox.Text <> "" Then
                        .Memo = Me.TransferMemoTextBox.Text
                    Else
                        .Memo = "Credit Transfer "
                    End If
                ElseIf _TransType = 16 Then 'Capitalization
                    If Me.TransferMemoTextBox.Visible And Me.TransferMemoTextBox.Text <> "" Then
                        .Memo = Me.TransferMemoTextBox.Text
                    Else
                        .Memo = "Capitalization "
                    End If
                ElseIf _TransType = 17 Then 'Amortization
                    If Me.TransferMemoTextBox.Visible And Me.TransferMemoTextBox.Text <> "" Then
                        .Memo = Me.TransferMemoTextBox.Text
                    Else
                        .Memo = "Amortization "
                    End If
                ElseIf _TransType = 22 Then 'Make Refund
                    If Me.DialogJournalMemoTextBox.Visible And Me.DialogJournalMemoTextBox.Text <> "" Then
                        .Memo = Me.DialogJournalMemoTextBox.Text
                    Else
                        .Memo = "Make Refund "
                    End If
                ElseIf _TransType = 23 Then 'Receive Refund
                    If Me.DialogJournalMemoTextBox.Visible And Me.DialogJournalMemoTextBox.Text <> "" Then
                        .Memo = Me.DialogJournalMemoTextBox.Text
                    Else
                        .Memo = "Receive Refund "
                    End If
                Else
                    .Memo = Me.DialogJournalMemoTextBox.Text
                    If PO4Bill = True Then
                        .Memo = "PO with a Bill"
                        JournNoGen = "PO "
                    End If
                End If

                .CustMsg = Me.DialogJournalCustMsgTextBox.Text
                .PONo = Me.DialogJournalPONoTextBox.Text
                .ChequeNo = Me.DialogJournalChequeNoTextBox.Text
                .BillRecd = Me.DialogJournalBillRecdCheckBox.Checked
                .Billed = False
                .Credit = False
                .InclVAT = Me.DialogJournalInclVATCheckBox.Checked
                .ToBePrinted = Me.DialogJournalToBePrintedCheckBox.Checked
                .Undeposited = Me.DialogJournalUndepositedCheckBox.Checked
                .Delivered = Delivered
                .Paid = Me.DialogJournalPaidCheckBox.Checked
                .Void = Me.DialogJournalVoidCheckBox.Checked
                .JournalID = _journalID 'will not be sent to Insert procedure
                .JournalBSID = 0 '0 will be used by the ActPosting query
                .JournalPLID = 0 'DBNull.Value
                .AccountID = valAccountID

                If Me.TotalAmtTextBox.Text = "" Then
                    .Amount = 0.0
                Else
                    .Amount = CDec(Me.TotalAmtTextBox.Text)
                End If


                .DrCrID = _JCrDrID 'Account payable/Recievable(Dr/Cr)
                .Description = .Memo 'Me.DialogJournalMemoTextBox.Text

                If _TransType = 11 Or _TransType = 12 Then
                    MyDrCrAmt = .Amount
                End If
                .MyJournalRtnID = MyReturnedID

                'Check whether is a Bill or Invoice
                If _journalID = 0 Or converted = True Then

                    If _TransType = 1 Or _TransType = 2 Or _TransType = 4 Or _TransType = 11 Or _TransType = 12 Then '1=Invoice; 4=Bill; 11=Credit Memo; 12=Debit Memo
                        .AmtDue = CDec(Me.TotalAmtTextBox.Text)
                        Me.AmtDueTextBox.Text = CDec(Me.TotalAmtTextBox.Text)
                        NewAmtD = Me.AmtDueTextBox.Text

                        'check the credits
                        If WithCredits = True Then

                            If CDec(Me.TotalAmtTextBox.Text) < CreditsBF Then
                                CreditsUsed = CreditsBF - CDec(Me.TotalAmtTextBox.Text)

                                CreditsBal = CreditsBF - CreditsUsed

                                NewAmtD = 0.0
                            Else
                                CreditsUsed = CreditsBF

                                CreditsBal = CreditsBF
                                NewAmtD = CDec(Me.TotalAmtTextBox.Text) - CreditsBF
                            End If
                            .AmtDue = NewAmtD
                        End If


                    Else
                        .AmtDue = 0
                    End If
                ElseIf _journalID > 0 Then

                    FormatMe(Me.AmtDueTextBox)
                    .AmtDue = Me.AmtDueTextBox.Text
                    NewAmtD = Me.AmtDueTextBox.Text

                    If WithCredits = True Then

                        If CDec(Me.AmtDueTextBox.Text) < CreditsBF Then
                            CreditsUsed = CreditsBF - CDec(Me.AmtDueTextBox.Text)
                            NewAmtD = 0.0
                        Else
                            CreditsUsed = CreditsBF
                            NewAmtD = CDec(Me.AmtDueTextBox.Text) - CreditsBF
                        End If
                        .AmtDue = NewAmtD

                    End If

                End If


                If Me.DialogJournalAmountPaidTextBox.Visible = False Then
                    .AmtPaid = 0.0
                Else
                    If Me.DialogJournalAmountPaidTextBox.Text = "" Then
                        .AmtPaid = 0
                    Else
                        .AmtPaid = Me.DialogJournalAmountPaidTextBox.Text
                    End If
                End If

                .DepositedTo = Me.DepositedToRadioButton.Checked
                .ActDepositedTo = valDepositToID
                .UndepositedGrp = Me.GroupWithUndepositedRadioButton.Checked

                .Posted = _Posting ' is not a posting transaction, untill delivered
                .DateDue = Me.DialogJournalDateDueDateTimePicker.Value.Date

                .ClosedFY = _ClosedFY 'this is not a FY close out procedure
                .LastUpdated = Date.Now()

            Catch ex As Exception
                MessageBox.Show("Problem assigning Main Journal values to variables: " & ex.Message, "Values Assignment!")
            End Try

            ' If _journalID = 0 Then 'it is a new record, add

            Try
                If _TransType = 6 And Me.InKindCheckBox.Checked Then
                    .Paid = True
                    .Billed = True
                    .BillRecd = True
                End If

                If _journalID = 0 Then 'New Journal

                    MainMDI.StatusLabel.Text = "Creating new transaction ... "

                    .JournalNo = JournNoGen

                    If LoginStaffID = 0 Then LoginStaffID = 1

                    'call save Journal Procedure
                    Call .JournalCreate()

                    'call the posting procedure
                    .JournalID = .NewID 'reassigned after the Journal Save procedure which returns .NewID
                    PassedJID = .NewID


                    'code to generate Journal No
                    JournNo = TransactionSerialGen(PassedJID, _TransType)
                    .JournalNo = JournNo

                    JNewNo = JournNo
                    bMemo = "Bill on " & JournNo
                    bPONo = JournNo
                    Me.JournalNoTextBox.Text = JournNo


                Else 'Editing

                    PassedJID = .JournalID
                    Call .JournalEdit()

                End If

                bPOID = PassedJID

                If _TransType = 14 Or _TransType = 2 Or _TransType = 3 Or _TransType = 4 Then
                    Call SaveToOB(PassedJID)
                End If





                If _TransType = 8 Then
                    If IsNothing(frmTender.paymentDT) Then


                        Dim connectionString As String = GetConString() ' Your connection string method

                        Using connection As New OleDbConnection(connectionString)
                            connection.Open()
                            Dim transaction As OleDbTransaction = connection.BeginTransaction()
                            Dim gPayMthdID As Integer = valPymtID
                            Try
                                ' 1. First delete existing records for this JournalID
                                Dim deleteSQL As String = "DELETE FROM PaymentMethodDetails WHERE JournalID = ?"

                                Using deleteCmd As New OleDbCommand(deleteSQL, connection, transaction)
                                    deleteCmd.Parameters.AddWithValue("@JournalID", PassedJID)
                                    deleteCmd.ExecuteNonQuery()
                                End Using

                                ' 2. Insert new record
                                Dim insertSQL As String = "INSERT INTO PaymentMethodDetails " & _
                                                        "(PayMethodID, JournalID, CustomerID, Description, Amount) " & _
                                                        "VALUES (?, ?, ?, ?, ?)"

                                Using insertCmd As New OleDbCommand(insertSQL, connection, transaction)
                                    ' Parameters MUST be in exact order as SQL statement
                                    insertCmd.Parameters.AddWithValue("@PayMethodID", gPayMthdID)
                                    insertCmd.Parameters.AddWithValue("@JournalID", PassedJID)
                                    insertCmd.Parameters.AddWithValue("@CustomerID", valCustomerID)
                                    insertCmd.Parameters.AddWithValue("@Description", "Cash")
                                    insertCmd.Parameters.AddWithValue("@Amount", TotalAmt)
                                    '  insertCmd.Parameters.AddWithValue("@LastUpdated", DateTime.Now)

                                    Dim rowsAffected As Integer = insertCmd.ExecuteNonQuery()

                                    If rowsAffected > 0 Then
                                        transaction.Commit()
                                        MessageBox.Show("Payment method details saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    Else
                                        transaction.Rollback()
                                        MessageBox.Show("No records were saved.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    End If
                                End Using

                            Catch ex As Exception
                                transaction.Rollback()
                                MessageBox.Show("Error saving payment method details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End Try
                        End Using
                    Else

                        Dim recID As Integer = 0
                        For Each row As DataRow In frmTender.paymentDT.Rows

                            Dim change As Decimal = 0
                            Dim grandTotal As Decimal = 0
                            Dim paymentMode As String = row("Payment Mode")
                            Dim gPayMthdID As Integer = 1

                            Dim cash As Decimal = row("Amount")
                            Dim payMthdID As String = row("Payment Mode")

                            If payMthdID = "Cash" Then
                                gPayMthdID = 1
                            ElseIf payMthdID = "Mpesa" Then
                                gPayMthdID = 2
                            ElseIf payMthdID = "Cash & MPESA" Then
                                gPayMthdID = 99

                            Else

                                change = 0
                            End If
                            grandTotal = row("Amount") - change
                            Dim connectionString As String = GetConString() ' Your connection string method


                            Using connection As New OleDbConnection(connectionString)
                                connection.Open()
                                Dim transaction As OleDbTransaction = connection.BeginTransaction()

                                Try
                                    ' 1. First delete existing records for this JournalID

                                    If recID = 0 Then 'Just delete once because later you will be saving

                                        Dim deleteSQL As String = "DELETE FROM PaymentMethodsDetails WHERE JournalID = ?"

                                        Using deleteCmd As New OleDbCommand(deleteSQL, connection, transaction)
                                            deleteCmd.Parameters.AddWithValue("@JournalID", PassedJID)
                                            Dim ks As Integer = deleteCmd.ExecuteNonQuery()
                                        End Using
                                    End If



                                    ' 2. Insert new record
                                    Dim insertSQL As String = "INSERT INTO PaymentMethodsDetails " & _
                                                            "(PayMethodID, JournalID, CustomerID, Description, Amount) " & _
                                                            "VALUES (?, ?, ?, ?, ?)"

                                    Using insertCmd As New OleDbCommand(insertSQL, connection, transaction)
                                        ' Parameters MUST be in exact order as SQL statement
                                        insertCmd.Parameters.AddWithValue("@PayMethodID", gPayMthdID)
                                        insertCmd.Parameters.AddWithValue("@JournalID", PassedJID)
                                        insertCmd.Parameters.AddWithValue("@CustomerID", valCustomerID)
                                        insertCmd.Parameters.AddWithValue("@Description", paymentMode)
                                        insertCmd.Parameters.AddWithValue("@Amount", grandTotal)
                                        '   insertCmd.Parameters.AddWithValue("@LastUpdated", DateTime.Now)

                                        Dim rowsAffected As Integer = insertCmd.ExecuteNonQuery()

                                        If rowsAffected > 0 Then
                                            transaction.Commit()
                                            MessageBox.Show("Payment method details saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                        Else
                                            transaction.Rollback()
                                            MessageBox.Show("No records were saved.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        End If
                                    End Using

                                Catch ex As Exception
                                    transaction.Rollback()
                                    MessageBox.Show("Error saving payment method details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                End Try
                            End Using

                            recID += 1

                        Next
                        recID = 0

                    End If
                End If
                If con.State = ConnectionState.Closed Then con.Open()
                Dim AuditdDr As OleDbDataReader
                Dim myRows As New OleDbCommand
                Dim Query As String = ""

                Query = "SELECT Credits, JournalNo, TransTypeID, TotalAmt FROM Journal WHERE JournalID = " & PassedJID

                myRows.CommandText = Query
                myRows.Connection = con
                AuditdDr = myRows.ExecuteReader()

                'Get the Pending Commissions and Remit Dues
                Do While AuditdDr.Read()
                    If Not AuditdDr("Credits") Is DBNull.Value Then MyPOCredits = AuditdDr("Credits")
                    If Not AuditdDr("JournalNo") Is DBNull.Value Then AuditTransNo = AuditdDr("JournalNo")
                    If Not AuditdDr("TransTypeID") Is DBNull.Value Then AuditTransTypeID = AuditdDr("TransTypeID")
                    If Not AuditdDr("TotalAmt") Is DBNull.Value Then AuditAmount = AuditdDr("TotalAmt")
                    Exit Do
                Loop

                If Not AuditdDr Is Nothing Then If Not AuditdDr.IsClosed Then AuditdDr.Close()

                Call TransactionAudit()

            Catch ex As Exception
                MessageBox.Show("Problem saving data: " & ex.ToString(), "Saving Journal")
            End Try


            'Update other Tables after credits

            'Link the payments

            Dim mk As Integer = 0
            Dim mks As Integer = Me.OtherFamilyMembersDataGridView.Rows.Count - 1


            If _TransType = 8 Or _TransType = 1 Then

                Call SaveOtherFamilyMembers(valCustomerID, PassedJID)
            ElseIf _TransType = 11 Then
                'Delete the Relationship
                'Delete the Current Details to Allow new list
                Dim mjPassedID As Integer = GetCurrentJournalID()

                Dim DelRows As New OleDbCommand
                Dim DelStr As String = "DELETE * FROM OtherFamilyMembersJournal WHERE MemberID = " & valCustomerID & " And JournalID = " & mjPassedID
                DelRows.CommandText = DelStr
                DelRows.Connection = con
                Dim mkst As Integer = DelRows.ExecuteNonQuery()
            End If

            'Update other Tables after credits
            If WithCredits = True Then

                If _TransType = 1 Then

                    Dim MyCrID As Integer
                    Dim OverPayAmt As Double = 0.0

                    If con.State = ConnectionState.Closed Then con.Open()
                    Dim PrePayDr As OleDbDataReader
                    Dim myPrepayRows As New OleDbCommand
                    Dim PrPayQuery As String = ""
                    Dim CustPayQuery As String = ""
                    PrPayQuery = "SELECT CustomerOverPaymentID As OverPaymentID, Amount FROM CustomerOverPayment WHERE CustomerID = " & valCustomerID

                    myPrepayRows.CommandText = PrPayQuery
                    myPrepayRows.Connection = con
                    PrePayDr = myPrepayRows.ExecuteReader()

                    Do While PrePayDr.Read()
                        If Not PrePayDr("OverPaymentID") Is DBNull.Value Then MyCrID = PrePayDr("OverPaymentID")
                        If Not PrePayDr("Amount") Is DBNull.Value Then OverPayAmt = PrePayDr("Amount")
                        Exit Do
                    Loop

                    If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

                    myPrepayRows.Dispose()


                    PrPayQuery = "UPDATE CustomerOverPayment SET Amount = " & (OverPayAmt - CreditsBal) & _
                                                 " WHERE (CustomerOverPaymentID = " & MyCrID & ")"

                    myPrepayRows.CommandText = PrPayQuery
                    myPrepayRows.Connection = con
                    myPrepayRows.ExecuteNonQuery()


                    Dim myNewPaid As Boolean = False
                    Dim myNewRefundable As Boolean = False
                    Dim myNewCredits As Double = 0.0

                    If con.State = ConnectionState.Closed Then con.Open()
                    If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

                    myPrepayRows.Dispose()

                    PrPayQuery = "SELECT Credits FROM Journal WHERE JournalID = " & PassedJID
                    myPrepayRows.CommandText = PrPayQuery
                    myPrepayRows.Connection = con
                    PrePayDr = myPrepayRows.ExecuteReader()
                    Do While PrePayDr.Read()
                        If Not PrePayDr("Credits") Is DBNull.Value Then myNewCredits = PrePayDr("Credits")
                        Exit Do
                    Loop
                    If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

                    myPrepayRows.Dispose()

                    If NewAmtD = 0.0 Then
                        myNewPaid = True
                        myNewRefundable = True
                    Else
                        myNewPaid = False
                    End If

                    If con.State = ConnectionState.Closed Then con.Open()
                    Dim JcrRows As New OleDbCommand
                    Dim jcrStr As String = "UPDATE Journal SET Credits = " & (CreditsUsed + myNewCredits) & _
                                                 ", Paid = " & myNewPaid & _
                                                 ", Refundable = " & myNewRefundable & _
                                                 " WHERE (JournalID = " & PassedJID & ")"
                    JcrRows.CommandText = jcrStr
                    JcrRows.Connection = con
                    JcrRows.ExecuteNonQuery()

                    'Credit the Amount spent
                    'Post
                    'Cr AR
                    .AccountID = valAccountID 'AR
                    .DrCrID = 2 'Credit
                    .Description = "Advanced Recieved"
                    .Amount = CreditsUsed

                    Call .NewPosting()

                    'Debit Advance Payment
                    .AccountID = 45 'Advance Pymt
                    .DrCrID = 1 'Debit
                    .Amount = CreditsUsed

                    Call .NewPosting()

                ElseIf _TransType = 2 Or _TransType = 4 Then

                    Dim MyCrID As Integer = 0
                    Dim OverPayAmt As Double = 0.0

                    If con.State = ConnectionState.Closed Then con.Open()
                    Dim PrePayDr As OleDbDataReader = Nothing
                    Dim myPrepayRows As New OleDbCommand
                    Dim PrPayQuery As String = ""

                    PrPayQuery = "SELECT SupplierOverPaymentID As OverPaymentID, Amount FROM SupplierOverPayment WHERE SupplierID = " & valSupplierID

                    myPrepayRows.CommandText = PrPayQuery
                    myPrepayRows.Connection = con
                    PrePayDr = myPrepayRows.ExecuteReader()

                    Do While PrePayDr.Read()
                        If Not PrePayDr("OverPaymentID") Is DBNull.Value Then MyCrID = PrePayDr("OverPaymentID")
                        If Not PrePayDr("Amount") Is DBNull.Value Then OverPayAmt = PrePayDr("Amount")
                        Exit Do
                    Loop

                    If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

                    myPrepayRows.Dispose()

                    Dim m As Double = OverPayAmt - CreditsUsed
                    Dim d As Double = OverPayAmt - CreditsBal

                    PrPayQuery = "UPDATE SupplierOverPayment SET Amount = " & (OverPayAmt - CreditsBal) & _
                                                 " WHERE (SupplierOverPaymentID = " & MyCrID & ")"

                    myPrepayRows.CommandText = PrPayQuery
                    myPrepayRows.Connection = con
                    myPrepayRows.ExecuteNonQuery()



                    Dim RltedPOID As Integer
                    Dim CreditsVal As Double = 0.0
                    Dim PaidVal As Boolean = False
                    Dim RefundableVal As Boolean = False
                    If NewAmtD = 0.0 Then
                        PaidVal = True
                        RefundableVal = True
                    End If

                    myPrepayRows.Dispose()

                    If con.State = ConnectionState.Closed Then con.Open()
                    If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()
                    PrPayQuery = "SELECT ConvertedJID, Credits FROM Journal WHERE JournalID = " & PassedJID
                    myPrepayRows.CommandText = PrPayQuery
                    myPrepayRows.Connection = con
                    PrePayDr = myPrepayRows.ExecuteReader()
                    Do While PrePayDr.Read()
                        If Not PrePayDr("ConvertedJID") Is DBNull.Value Then RltedPOID = PrePayDr("ConvertedJID")
                        If Not PrePayDr("Credits") Is DBNull.Value Then CreditsVal = PrePayDr("Credits")

                        Exit Do
                    Loop
                    If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

                    myPrepayRows.Dispose()

                    PrPayQuery = "UPDATE Journal SET Credits = " & (CreditsVal + CreditsUsed) & _
                                                ", Paid = " & PaidVal & _
                                                ", Refundable = " & RefundableVal & _
                                                 " WHERE (JournalID = " & PassedJID & ")"

                    myPrepayRows.CommandText = PrPayQuery
                    myPrepayRows.Connection = con
                    myPrepayRows.ExecuteNonQuery()

                    myPrepayRows.Dispose()

                    If _TransType = 4 Then 'Bill

                        CreditsVal = 0.0
                        PaidVal = False
                        RefundableVal = False

                        If con.State = ConnectionState.Closed Then con.Open()

                        If NewAmtD = 0.0 Then
                            PaidVal = True
                            RefundableVal = True
                        End If

                        If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()
                        PrPayQuery = "SELECT Credits FROM Journal WHERE JournalID = " & RltedPOID

                        myPrepayRows.CommandText = PrPayQuery
                        myPrepayRows.Connection = con
                        PrePayDr = myPrepayRows.ExecuteReader()
                        Do While PrePayDr.Read()
                            If Not PrePayDr("Credits") Is DBNull.Value Then CreditsVal = PrePayDr("Credits")
                            Exit Do
                        Loop
                        If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

                        myPrepayRows.Dispose()

                        PrPayQuery = "UPDATE Journal SET Credits = " & (CreditsVal + CreditsUsed) & _
                                                    ", Paid = " & PaidVal & _
                                                    ", Refundable = " & RefundableVal & _
                                                     " WHERE (JournalID = " & RltedPOID & ")"

                        myPrepayRows.CommandText = PrPayQuery
                        myPrepayRows.Connection = con
                        myPrepayRows.ExecuteNonQuery()


                    End If

                    'Post
                    'Cr AP
                    .AccountID = valAccountID 'AP
                    .DrCrID = 1 'Debit
                    .Description = "Advanced Recieved"
                    .Amount = CreditsUsed
                    Call .NewPosting()

                    'Credit Advance Payment
                    .AccountID = 46 'Advance Pymt
                    .DrCrID = 2 'Credit
                    .Amount = CreditsUsed
                    Call .NewPosting()

                End If

            End If

            ''OLD CODE About Posting!!
            'If WithCredits = True Then

            '    If _TransType = 1 Then

            '        Dim MyCrID As Integer
            '        Dim OverPayAmt As Double = 0.0

            '        If con.State = ConnectionState.Closed Then con.Open()
            '        Dim PrePayDr As OleDbDataReader
            '        Dim myPrepayRows As New OleDbCommand
            '        Dim PrPayQuery As String = ""

            '        PrPayQuery = "SELECT CustomerOverPaymentID As OverPaymentID, Amount FROM CustomerOverPayment WHERE CustomerID = " & valCustomerID

            '        myPrepayRows.CommandText = PrPayQuery
            '        myPrepayRows.Connection = con
            '        PrePayDr = myPrepayRows.ExecuteReader()

            '        Do While PrePayDr.Read()
            '            If Not PrePayDr("OverPaymentID") Is DBNull.Value Then MyCrID = PrePayDr("OverPaymentID")
            '            If Not PrePayDr("Amount") Is DBNull.Value Then OverPayAmt = PrePayDr("Amount")
            '            Exit Do
            '        Loop

            '        If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

            '        myPrepayRows = Nothing

            '        PrPayQuery = "UPDATE CustomerOverPayment SET Amount = " & (OverPayAmt - CreditsUsed) & _
            '                                     " WHERE (CustomerOverPaymentID = " & MyCrID & ")"

            '        myPrepayRows.CommandText = PrPayQuery
            '        myPrepayRows.Connection = con
            '        myPrepayRows.ExecuteNonQuery()


            '        Dim myNewPaid As Boolean = False
            '        Dim myNewRefundable As Boolean = False
            '        Dim myNewCredits As Double = 0.0

            '        If con.State = ConnectionState.Closed Then con.Open()
            '        If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

            '        myPrepayRows.Dispose()

            '        PrPayQuery = "SELECT Credits FROM Journal WHERE JournalID = " & PassedJID
            '        myPrepayRows.CommandText = PrPayQuery
            '        myPrepayRows.Connection = con
            '        PrePayDr = myPrepayRows.ExecuteReader()
            '        Do While PrePayDr.Read()
            '            If Not PrePayDr("Credits") Is DBNull.Value Then myNewCredits = PrePayDr("Credits")
            '            Exit Do
            '        Loop
            '        If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

            '        myPrepayRows.Dispose()

            '        If NewAmtD = 0.0 Then
            '            myNewPaid = True
            '            myNewRefundable = True
            '        Else
            '            myNewPaid = False
            '        End If

            '        If con.State = ConnectionState.Closed Then con.Open()
            '        Dim JcrRows As New OleDbCommand
            '        Dim jcrStr As String = "UPDATE Journal SET Credits = " & (CreditsUsed + myNewCredits) & _
            '                                     ", Paid = " & myNewPaid & _
            '                                     ", Refundable = " & myNewRefundable & _
            '                                     " WHERE (JournalID = " & PassedJID & ")"
            '        JcrRows.CommandText = jcrStr
            '        JcrRows.Connection = con
            '        JcrRows.ExecuteNonQuery()


            '        'Post
            '        'Cr AR
            '        .AccountID = valAccountID 'AR
            '        .DrCrID = 2 'Credit
            '        .Description = "Advanced Recieved"
            '        .Amount = CreditsUsed
            '        Call .NewPosting()

            '        'Debit Advance Payment
            '        .AccountID = 45 'Advance Pymt
            '        .DrCrID = 1 'Debit
            '        .Amount = CreditsUsed
            '        Call .NewPosting()

            '    ElseIf _TransType = 2 Or _TransType = 4 Then

            '        Dim MyCrID As Integer = 0
            '        Dim OverPayAmt As Double = 0.0

            '        If con.State = ConnectionState.Closed Then con.Open()
            '        Dim PrePayDr As OleDbDataReader = Nothing
            '        Dim myPrepayRows As New OleDbCommand
            '        Dim PrPayQuery As String = ""

            '        PrPayQuery = "SELECT SupplierOverPaymentID As OverPaymentID, Amount FROM SupplierOverPayment WHERE SupplierID = " & valSupplierID

            '        myPrepayRows.CommandText = PrPayQuery
            '        myPrepayRows.Connection = con
            '        PrePayDr = myPrepayRows.ExecuteReader()

            '        Do While PrePayDr.Read()
            '            If Not PrePayDr("OverPaymentID") Is DBNull.Value Then MyCrID = PrePayDr("OverPaymentID")
            '            If Not PrePayDr("Amount") Is DBNull.Value Then OverPayAmt = PrePayDr("Amount")
            '            Exit Do
            '        Loop

            '        If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

            '        myPrepayRows.Dispose()

            '        PrPayQuery = "UPDATE SupplierOverPayment SET Amount = " & (OverPayAmt - CreditsUsed) & _
            '                                     " WHERE (SupplierOverPaymentID = " & MyCrID & ")"

            '        myPrepayRows.CommandText = PrPayQuery
            '        myPrepayRows.Connection = con
            '        myPrepayRows.ExecuteNonQuery()


            '        Dim RltedPOID As Integer
            '        Dim CreditsVal As Double = 0.0
            '        Dim PaidVal As Boolean = False
            '        Dim RefundableVal As Boolean = False
            '        If NewAmtD = 0.0 Then
            '            PaidVal = True
            '            RefundableVal = True
            '        End If

            '        myPrepayRows.Dispose()

            '        If con.State = ConnectionState.Closed Then con.Open()
            '        If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()
            '        PrPayQuery = "SELECT ConvertedJID, Credits FROM Journal WHERE JournalID = " & PassedJID
            '        myPrepayRows.CommandText = PrPayQuery
            '        myPrepayRows.Connection = con
            '        PrePayDr = myPrepayRows.ExecuteReader()
            '        Do While PrePayDr.Read()
            '            If Not PrePayDr("ConvertedJID") Is DBNull.Value Then RltedPOID = PrePayDr("ConvertedJID")
            '            If Not PrePayDr("Credits") Is DBNull.Value Then CreditsVal = PrePayDr("Credits")
            '            Exit Do
            '        Loop
            '        If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

            '        myPrepayRows.Dispose()

            '        PrPayQuery = "UPDATE Journal SET Credits = " & (CreditsVal + CreditsUsed) & _
            '                                    ", Paid = " & PaidVal & _
            '                                    ", Refundable = " & RefundableVal & _
            '                                     " WHERE (JournalID = " & PassedJID & ")"

            '        myPrepayRows.CommandText = PrPayQuery
            '        myPrepayRows.Connection = con
            '        myPrepayRows.ExecuteNonQuery()

            '        myPrepayRows.Dispose()

            '        If _TransType = 4 Then 'Bill

            '            CreditsVal = 0.0
            '            PaidVal = False
            '            RefundableVal = False

            '            If con.State = ConnectionState.Closed Then con.Open()

            '            If NewAmtD = 0.0 Then
            '                PaidVal = True
            '                RefundableVal = True
            '            End If

            '            If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()
            '            PrPayQuery = "SELECT Credits FROM Journal WHERE JournalID = " & RltedPOID

            '            myPrepayRows.CommandText = PrPayQuery
            '            myPrepayRows.Connection = con
            '            PrePayDr = myPrepayRows.ExecuteReader()
            '            Do While PrePayDr.Read()
            '                If Not PrePayDr("Credits") Is DBNull.Value Then CreditsVal = PrePayDr("Credits")
            '                Exit Do
            '            Loop
            '            If Not PrePayDr Is Nothing Then If Not PrePayDr.IsClosed Then PrePayDr.Close()

            '            myPrepayRows.Dispose()

            '            PrPayQuery = "UPDATE Journal SET Credits = " & (CreditsVal + CreditsUsed) & _
            '                                        ", Paid = " & PaidVal & _
            '                                        ", Refundable = " & RefundableVal & _
            '                                         " WHERE (JournalID = " & RltedPOID & ")"

            '            myPrepayRows.CommandText = PrPayQuery
            '            myPrepayRows.Connection = con
            '            myPrepayRows.ExecuteNonQuery()

            '        End If

            '        'Post
            '        'Cr AP
            '        .AccountID = valAccountID 'AP
            '        .DrCrID = 1 'Debit
            '        .Description = "Advanced Recieved"
            '        .Amount = CreditsUsed
            '        Call .NewPosting()

            '        'Credit Advance Payment
            '        .AccountID = 46 'Advance Pymt
            '        .DrCrID = 2 'Credit
            '        .Amount = CreditsUsed
            '        Call .NewPosting()

            '    End If

            'End If

            If _TransType = 4 Then
                _Posting = False
            End If


            'TRANSACTION POSTING STARTS HERE
            'Check whether to save to the act posting or not
            If _Posting = True Then
                'delete the old posted Records
                Call DelActPosting(.JournalID)

                Try
                    .StaffID = LoginStaffID

                    Select Case _TransType

                        'save the main Journal details to the ActPosting
                        Case 21 'Cheque

                            'Save Accounts Payable
                            .AccountID = valAccountID 'Bank
                            .Amount = TotalAmt
                            .DrCrID = 2 'Credit
                            .StaffID = LoginStaffID
                            Call .NewPosting()

                        Case 3 'Make Payment

                            i = 0
                            Dim Rcount As Integer = 0
                            Dim rwCount As Integer = Me.DialogJournalPayBillDataGridView.RowCount

                            If CheckAccount() = False Then

                                If bsGridActive = True And ItmTab Then
                                    Call SaveBSOnly(PassedJID)
                                End If

                                If plGridActive = True And ExpTab Then
                                    ' Call SavePLOnly(PassedJID)
                                End If

                            Else

                                'Others

                            End If


                            Do While i < rwCount 'i is rowIndex

                                Dim BAmtDue As Double = 0.0
                                Dim BAmtPaid As Double = 0.0
                                Dim BAmtPayable As Double = 0.0
                                Dim MyID As Integer = 0

                                'Dim BAmtDue As Double = 0.0

                                If Me.DialogJournalPayBillDataGridView(PayBillAppTo, i).Value = True Then

                                    Dim SlipID As Integer = 0
                                    Dim myCurClassID As Integer = 0

                                    If Me.DialogJournalPayBillDataGridView(PayBillDataGridSlipID.DisplayIndex, i).Value Is DBNull.Value Then Me.DialogJournalPayBillDataGridView(PayBillDataGridSlipID.DisplayIndex, i).Value = 0
                                    If Me.DialogJournalPayBillDataGridView(PayBillDataGridSlipID.DisplayIndex, i).Value Is Nothing Then Me.DialogJournalPayBillDataGridView(PayBillDataGridSlipID.DisplayIndex, i).Value = 0

                                    SlipID = Me.DialogJournalPayBillDataGridView(PayBillDataGridSlipID.DisplayIndex, i).Value

                                    myCurClassID = Me.DialogJournalPayBillDataGridView(PayBillDataGridClassID.DisplayIndex, i).Value

                                    MyID = Me.DialogJournalPayBillDataGridView(PayBillJID, i).Value

                                    BAmtDue = Me.DialogJournalPayBillDataGridView(PayBillAmtDue, i).Value
                                    BAmtPaid = Me.DialogJournalPayBillDataGridView(PayBillPayment, i).Value
                                    If BAmtPaid > BAmtDue Then
                                        BAmtPayable = BAmtDue
                                    Else
                                        BAmtPayable = BAmtPaid
                                    End If

                                    'Save Accounts Payable
                                    .AccountID = valAccountID 'AP
                                    .Amount = BAmtPayable
                                    .DrCrID = 1 'Debit
                                    .ClassID = myCurClassID

                                    Call .NewPosting()

                                    'Added code to cater for the Assets

                                    If Me.InKindCheckBox.Checked Then

                                        If bsGridActive = True And ItmTab Then
                                            Call SaveBSOnly(PassedJID)
                                        End If
                                        'Save Bank Account
                                        .AccountID = 54 'Asset(Bank)
                                        .DrCrID = 2 'Credit
                                        .Amount = BAmtPaid
                                        .StaffID = LoginStaffID
                                        Call .NewPosting()


                                    Else
                                        'Save Bank Account
                                        .AccountID = Me.valDepositToID 'Asset(Bank)
                                        .DrCrID = 2 'Credit
                                        .Amount = BAmtPaid
                                        .StaffID = LoginStaffID
                                        Call .NewPosting()
                                    End If



                                    Rcount += 1

                                    Call UpdateJBSandJPL(MyID, BAmtPayable)

                                    If con.State = ConnectionState.Closed Then con.Open()
                                    Dim SlpDr As OleDbDataReader = Nothing
                                    Dim mySlpRows As New OleDbCommand
                                    Dim SlpQuery As String = ""

                                    SlpQuery = "UPDATE PayslipItems SET Closed = True WHERE SlipID = " & SlipID

                                    mySlpRows.CommandText = SlpQuery
                                    mySlpRows.Connection = con
                                    mySlpRows.ExecuteNonQuery()

                                End If
                                i += 1
                            Loop

                            If Rcount > 0 Then
                                IsAdvance = False
                            Else
                                IsAdvance = True
                            End If
                            i = 0

                            If Me.UnusedCreditsTextBox.Text = "" Then
                                Me.UnusedCreditsTextBox.Text = 0
                            End If
                            If Me.NewCreditsTextBox.Text = "" Then
                                Me.NewCreditsTextBox.Text = 0
                            End If
                            If Me.TotalAmtDueTextBox.Text = "" Then
                                Me.TotalAmtDueTextBox.Text = 0
                            End If

                            Dim pCrBF As Double = Me.UnusedCreditsTextBox.Text
                            Dim pNewCr As Double = Me.NewCreditsTextBox.Text


                            If pNewCr > 0 Then

                                .Description = "Prepayments"

                                'Save Accounts Payable
                                .AccountID = 46 'AP
                                .DrCrID = 1 'Debit
                                .Amount = pNewCr
                                .StaffID = LoginStaffID
                                Call .NewPosting()

                                If Not Me.InKindCheckBox.Checked Then .AccountID = valDepositToID Else .AccountID = 54
                                .DrCrID = 2 'Credit
                                .Amount = pNewCr
                                .StaffID = LoginStaffID
                                Call .NewPosting()

                            End If


                            If pCrBF > 0 Then

                                .Description = "Applied Credits"

                                .AccountID = valDepositToID 'valAccountID 'AP
                                .DrCrID = 1 'Debit
                                .Amount = pCrBF
                                .StaffID = LoginStaffID
                                Call .NewPosting()

                                'Credit Pre-Payment
                                .AccountID = 46 'Prepayments Account
                                .DrCrID = 2 'Credit
                                .Amount = pCrBF
                                .StaffID = LoginStaffID
                                Call .NewPosting()

                            End If

                            'update Credits/ Check the Earlier Payments/ Update Journal

                            Call CrBF_UnUsedCr(PassedJID, pCrBF, pNewCr)

                            Dim CrToUpdate As Double = pNewCr - pCrBF

                            Dim OverPayID As Integer = 0
                            Dim OverPayAmt As Double = 0.0

                            If con.State = ConnectionState.Closed Then con.Open()
                            Dim OvPayDr As OleDbDataReader = Nothing
                            Dim myOvPayRows As New OleDbCommand
                            Dim OvPayQuery As String = ""

                            'To be Updated for Currency

                            OvPayQuery = "SELECT SupplierOverPaymentID As OverPaymentID, Amount FROM SupplierOverPayment WHERE SupplierID = " & valSupplierID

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
                                     " VALUES (" & valSupplierID & ", " & _
                                     CrToUpdate & ", '" & _
                                     Date.Now() & "')"

                                myOvPayRows.CommandText = OvPayQuery
                                myOvPayRows.Connection = con
                                myOvPayRows.ExecuteNonQuery()


                            End If


                        Case 22  'Make Refund

                            i = 0
                            Dim rwCount As Integer = Me.MakeRefundDataGridView.RowCount

                            Do While i < rwCount

                                Dim BAmtPaid As Double = 0.0
                                'Dim BAmtDue As Double = 0.0
                                Dim myCurClassID As Integer = 0

                                If Me.MakeRefundDataGridView(MakeRefAppTo, i).Value = True Then
                                    BAmtPaid = Me.MakeRefundDataGridView(MakeRefPayment, i).Value
                                    myCurClassID = Me.MakeRefundDataGridView(MakeRefundDataGridClassID.DisplayIndex, i).Value

                                    'Save Accounts Payable
                                    .AccountID = valAccountID 'AR
                                    .Amount = BAmtPaid
                                    .DrCrID = 1 'Debit
                                    .StaffID = LoginStaffID
                                    .ClassID = myCurClassID

                                    Call .NewPosting()

                                    'Save Bank Account
                                    .AccountID = Me.valDepositToID 'Asset(Bank)
                                    .Amount = BAmtPaid
                                    .DrCrID = 2 'Credit
                                    .StaffID = LoginStaffID
                                    Call .NewPosting()

                                End If
                                i += 1
                            Loop
                            i = 0

                        Case 5  'Receive Payment

                            Dim myDrAC As Integer = 0
                            i = 0
                            Dim Rcount As Integer = 0
                            Dim rwCount As Integer = Me.DialogJournalRecvPymtDataGridView.RowCount

                            If CheckAccount() = False Then

                                If bsGridActive = True And ItmTab Then

                                    If JournItmTyp = 1 Then
                                        '.AccountID = 53
                                        '.DrCrID = 2
                                        '.Description = "In-Kind Donation/Service"
                                        '.Amount = PostedAmt
                                        '.StaffID = LoginStaffID
                                        'Call .NewPosting()

                                    End If

                                    Call SaveBSOnly(PassedJID)

                                End If

                                If plGridActive = True And ExpTab Then

                                    Call SavePLOnly(PassedJID)

                                    'DEBIT EXPENSES ACOUNT done when doing PL

                                End If

                            Else

                                'Others

                            End If

                            Do While i < rwCount

                                Dim myCurClassID As Integer = 0

                                Dim BAmtDue As Double = 0.0
                                Dim BAmtPaid As Double = 0.0
                                Dim BAmtPayable As Double = 0.0
                                Dim MyID As Integer = 0

                                'Dim BAmtDue As Double = 0.0

                                If Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, i).Value = True Then

                                    BAmtDue = Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, i).Value
                                    BAmtPaid = Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, i).Value
                                    myCurClassID = Me.DialogJournalRecvPymtDataGridView(RecvPymtDataGridClassID.DisplayIndex, i).Value

                                    MyID = Me.DialogJournalRecvPymtDataGridView(RcvPymtJID, i).Value

                                    If BAmtPaid > BAmtDue Then
                                        BAmtPayable = BAmtDue
                                    Else
                                        BAmtPayable = BAmtPaid
                                    End If

                                    Rcount += 1

                                    'Save Accounts Recievable

                                    'CHECK IF THE OTHER ACCOUNT IS SELECTED AS THE AR

                                    .AccountID = valAccountID 'AR
                                    .DrCrID = 2 'Credit
                                    .Amount = BAmtPayable
                                    .StaffID = LoginStaffID
                                    .ClassID = myCurClassID

                                    Call .NewPosting()


                                    If Me.InKindCheckBox.Checked Then

                                        If bsGridActive = True And ItmTab Then
                                            Call SaveBSOnly(PassedJID)
                                        End If

                                        If plGridActive = True And ExpTab Then
                                            Call SavePLOnly(PassedJID)
                                        End If

                                        .AccountID = 53
                                        .Amount = BAmtPaid
                                        .DrCrID = 1 'Debit
                                        .StaffID = LoginStaffID
                                        Call .NewPosting()

                                    Else
                                        'Save Bank Account
                                        If Me.GroupWithUndepositedRadioButton.Checked = True Then
                                            .AccountID = 4 'Asset(Undeposited Fund Ac)
                                        Else
                                            .AccountID = Me.valDepositToID 'Asset(Bank Ac)
                                        End If

                                        .Amount = BAmtPaid
                                        .DrCrID = 1 'Debit
                                        .StaffID = LoginStaffID
                                        Call .NewPosting()
                                    End If



                                    Call UpdateJBSandJPL(MyID, BAmtPayable)

                                End If
                                i += 1
                            Loop
                            i = 0


                            If Rcount > 0 Then
                                IsAdvance = False
                            Else
                                IsAdvance = True
                            End If

                            If Me.UnusedCreditsTextBox.Text = "" Then
                                Me.UnusedCreditsTextBox.Text = 0
                            End If
                            If Me.NewCreditsTextBox.Text = "" Then
                                Me.NewCreditsTextBox.Text = 0
                            End If

                            Dim pCrBF As Double = Me.UnusedCreditsTextBox.Text
                            Dim pNewCr As Double = Me.NewCreditsTextBox.Text


                            If pNewCr > 0 Then

                                .Description = "Advance Receipts"

                                'Save Accounts Recievable
                                .AccountID = 45 'AR
                                .DrCrID = 2 'Credit
                                .Amount = pNewCr
                                .StaffID = LoginStaffID
                                Call .NewPosting()

                                'Save Bank Accounts/ affect the stock
                                If Not Me.InKindCheckBox.Checked Then .AccountID = Me.valDepositToID Else .AccountID = 53 'Asset(Bank)
                                .DrCrID = 1 'Debit
                                .Amount = pNewCr
                                Call .NewPosting()

                            End If

                            If pCrBF > 0 Then
                                .Description = "Applied Credits"

                                'Save Accounts Recievable
                                .AccountID = valAccountID 'Escrow ' valAccountID 'AR
                                .DrCrID = 2 'Credit
                                .Amount = pCrBF
                                .StaffID = LoginStaffID
                                Call .NewPosting()


                                'Save Accounts Recievable
                                .AccountID = 45 'Advance Receipts
                                .DrCrID = 1 'Debit
                                .Amount = pCrBF
                                .StaffID = LoginStaffID
                                Call .NewPosting()

                            End If

                            'update Credits
                            Call CrBF_UnUsedCr(PassedJID, pCrBF, pNewCr)

                            Dim CrToUpdate As Double = pNewCr - pCrBF

                            Dim OverPayID As Integer = 0
                            Dim OverPayAmt As Double = 0.0

                            If CrToUpdate > 0 Then

                                If con.State = ConnectionState.Closed Then con.Open()
                                Dim OvPayDr As OleDbDataReader
                                Dim myOvPayRows As New OleDbCommand
                                Dim OvPayQuery As String = ""

                                OvPayQuery = "SELECT CustomerOverPaymentID As OverPaymentID, Amount FROM CustomerOverPayment WHERE CustomerID = " & valCustomerID

                                myOvPayRows.CommandText = OvPayQuery
                                myOvPayRows.Connection = con
                                OvPayDr = myOvPayRows.ExecuteReader()

                                Do While OvPayDr.Read()
                                    If Not OvPayDr("OverPaymentID") Is DBNull.Value Then OverPayID = OvPayDr("OverPaymentID")
                                    If Not OvPayDr("Amount") Is DBNull.Value Then OverPayAmt = OvPayDr("Amount")
                                    Exit Do
                                Loop

                                If Not OvPayDr Is Nothing Then If Not OvPayDr.IsClosed Then OvPayDr.Close()

                                myOvPayRows.Dispose() '= Nothing

                                If OverPayID > 0 Then

                                    If con.State = ConnectionState.Closed Then con.Open()

                                    OvPayQuery = "UPDATE CustomerOverPayment SET Amount = " & (OverPayAmt + CrToUpdate) & _
                                                                 " WHERE (CustomerOverPaymentID = " & OverPayID & ")"

                                    myOvPayRows.CommandText = OvPayQuery
                                    myOvPayRows.Connection = con
                                    myOvPayRows.ExecuteNonQuery()

                                    myOvPayRows.Dispose()

                                Else 'New Record

                                    If con.State = ConnectionState.Closed Then con.Open()

                                    myOvPayRows.Dispose()

                                    OvPayQuery = "INSERT INTO CustomerOverPayment (" & _
                                         "CustomerID, " & _
                                         "Amount, " & _
                                         "LastUpdated)" & _
                                         " VALUES (" & valCustomerID & ", " & _
                                         CrToUpdate & ", '" & _
                                         Date.Now() & "')"

                                    myOvPayRows.CommandText = OvPayQuery
                                    myOvPayRows.Connection = con
                                    myOvPayRows.ExecuteNonQuery()

                                    myOvPayRows.Dispose()

                                End If

                            End If

                        Case 23  'Receive Refund

                            i = 0
                            Dim rwCount As Integer = Me.ReceiveRefundDataGridView.RowCount

                            Do While i < rwCount 'i is rowIndex

                                Dim BAmtDue As Double = 0.0
                                Dim BAmtPaid As Double = 0.0
                                Dim BAmtPayable As Double = 0.0
                                'Dim BAmtDue As Double = 0.0
                                Dim myCurClassID As Integer = 0

                                If Me.ReceiveRefundDataGridView(MakeRefAppTo, i).Value = True Then

                                    myCurClassID = Me.ReceiveRefundDataGridView(ReceiveRefundDataGridClassID.DisplayIndex, i).Value

                                    BAmtDue = Me.ReceiveRefundDataGridView(RcvRefAmtDue, i).Value
                                    BAmtPaid = Me.ReceiveRefundDataGridView(RcvRefPayment, i).Value

                                    'Save Accounts Recievable
                                    .AccountID = valAccountID 'AP
                                    .Amount = BAmtPaid
                                    .DrCrID = 2 'Credit
                                    .StaffID = LoginStaffID
                                    Call .NewPosting()

                                    'Save Bank Account
                                    If Me.GroupWithUndepositedRadioButton.Checked = True Then
                                        .AccountID = 4 'Asset(Undeposited Fund Ac)
                                    Else
                                        .AccountID = Me.valDepositToID 'Asset(Bank Ac)
                                    End If
                                    .Amount = BAmtPaid
                                    .DrCrID = 1 'Debit
                                    .StaffID = LoginStaffID
                                    Call .NewPosting()

                                End If
                                i += 1
                            Loop
                            i = 0

                        Case 10 'Bank Transfer

                            valClassID = GetCurrentClassID()

                            .AccountID = valAccountID 'Asset
                            .ClassID = valClassID

                            .DrCrID = 2 'Credit
                            Call .NewPosting()

                            valClassID = GetCurrentClassID()
                            .ClassID = valClassID

                            .AccountID = Me.valDepositToID 'Asset(Bank)
                            .DrCrID = 1 'Debit
                            .StaffID = LoginStaffID
                            Call .NewPosting()

                        Case 16 'Capitalisation 

                            .AccountID = valAccountID 'Asset
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                            .AccountID = Me.valDepositToID 'Asset(Bank)
                            .DrCrID = 2 'Credit
                            .StaffID = LoginStaffID
                            Call .NewPosting()

                        Case 17  'Amortisation

                            'Save Asset Act Details
                            .AccountID = valAccountID
                            .DrCrID = 2
                            .StaffID = LoginStaffID
                            Call .NewPosting()

                            'Save Amortised Act Details
                            .AccountID = Me.valDepositToID
                            .DrCrID = 1
                            .StaffID = LoginStaffID
                            Call .NewPosting()

                        Case 1, 2, 6, 8, 11, 12, 14 'Other transactions



                            .Amount = PostedAmt
                            .StaffID = LoginStaffID
                            Call .NewPosting()

                            If _TransType = 6 And Me.InKindCheckBox.Checked Then
                                Dim myMemo As String = .Memo

                                .DrCrID = 1
                                Call .NewPosting()

                                .Memo = myMemo & " (Capitalization)"
                                .DrCrID = 2
                                .AccountID = 2
                                Call .NewPosting()
                            End If
                            'Case 4
                            '    If _TransType = 4 And BillfrmPO = False Then
                            '        Call .NewPosting()
                            '    End If

                    End Select

                Catch ex As Exception
                    MessageBox.Show("Problem saving data: " & ex.ToString(), "Posting New Journal")
                End Try

            End If


            '#####@@@@@@@@@@@@@-----PAYMENTS STARTS HERE-----@@@@@@@@@@@@@#####

            If _TransType = 5 Then 'Saving Received Payment


                If CheckAccount() = False Then


                    ' Call PymtSaveDetails(PassedJID, PymtDesc, pymtDated, PymtJNo, PymtOrgnAmt, PymtAmtDue, PymtAmtPaid, PymtInvJID)
                End If


                Dim rowRcvPymtCount As Integer = Me.DialogJournalRecvPymtDataGridView.RowCount

                i = 0

                Try

                    Do While i < rowRcvPymtCount 'i is rowIndex

                        If Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, i).Value = True Then
                            Dim PymtCheck As Double = Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, i).Value
                            If PymtCheck > 0 Then

                                Dim MyPayJID As Integer = 0
                                Dim PymtAmtDue As Double = 0.0

                                Dim PymtJID As Integer = PassedJID

                                Dim PymtInvJID As Integer = 0

                                PymtInvJID = Me.DialogJournalRecvPymtDataGridView(Me.DialogJournalRecvPymtDataGridJournalID.DisplayIndex, i).Value

                                Dim pymtDated As Date = Me.DialogJournalRecvPymtDataGridView(RcvPymtDated, i).Value
                                Dim PymtDesc As String = Me.DialogJournalRecvPymtDataGridView(RcvPymtDesc, i).Value
                                Dim PymtJNo As String = Me.DialogJournalRecvPymtDataGridView(RcvPymtJNo, i).Value
                                Dim PymtOrgnAmt As Double = Me.DialogJournalRecvPymtDataGridView(RcvPymtTotalAmt, i).Value
                                Dim PymtAmtPaid As Double = Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, i).Value
                                If PymtAmtPaid > Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, i).Value Then
                                    PymtAmtDue = 0.0
                                Else
                                    PymtAmtDue = Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, i).Value - PymtAmtPaid
                                End If

                                .StaffID = LoginStaffID
                                .PymtJournalID = Me.DialogJournalRecvPymtDataGridView(RcvPymtJID, i).Value
                                MyPayJID = .PymtJournalID

                                .PymtAppliedTo = Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, i).Value
                                .PymtAmtDue = PymtAmtDue
                                '.PymtCredits = Me.DialogJournalRecvPymtDataGridView(RcvPymtCredits, i).Value

                                'Variables for payment details

                                If .PymtAmtDue > 0 Then
                                    .PymtPaid = False
                                    MyPaid = False
                                Else
                                    .PymtPaid = True
                                    MyPaid = True
                                End If

                                Call PymtSaveDetails(PymtJID, PymtDesc, pymtDated, PymtJNo, PymtOrgnAmt, PymtAmtDue, PymtAmtPaid, PymtInvJID)
                                Call .PymtJournalEdit()

                                If con.State = ConnectionState.Closed Then con.Open()
                                Dim InvDr As OleDbDataReader = Nothing
                                Dim myInvRows As New OleDbCommand
                                Dim InvQuery As String = ""

                                InvQuery = "UPDATE Journal SET Refundable = True WHERE JournalID = " & MyPayJID

                                myInvRows.CommandText = InvQuery
                                myInvRows.Connection = con
                                myInvRows.ExecuteNonQuery()

                            End If

                        End If

                        i += 1
                    Loop

                    'reset i for use in subsequent codes
                    i = 0
                Catch ex As Exception
                    MessageBox.Show("Error updating Payment: " & ex.Message)
                End Try

            ElseIf _TransType = 3 Then 'Saving Bill Payment

                Dim rowBillPymtCount As Integer = Me.DialogJournalPayBillDataGridView.RowCount
                i = 0
                Try

                    Do While i < rowBillPymtCount 'i is rowIndex

                        If Me.DialogJournalPayBillDataGridView(PayBillAppTo, i).Value = True Then

                            Dim PymtCheck As Double = Me.DialogJournalPayBillDataGridView(PayBillPayment, i).Value

                            If PymtCheck > 0 Then

                                Dim MyPayJID As Integer = 0
                                Dim PymtAmtDue As Double = 0

                                Dim PymtJID As Integer = PassedJID

                                Dim PymtBillJID As Integer = 0

                                PymtBillJID = Me.DialogJournalPayBillDataGridView(Me.DialogJournalPayBillDataGridJournalID.DisplayIndex, i).Value

                                Dim pymtDated As Date = Me.DialogJournalPayBillDataGridView(PayBillDateDue, i).Value
                                Dim PymtDesc As String = Me.DialogJournalPayBillDataGridView(PayBillDesc, i).Value
                                Dim PymtJNo As String = Me.DialogJournalPayBillDataGridView(PayBillJNo, i).Value
                                Dim PymtOrgnAmt As Double = Me.DialogJournalPayBillDataGridView(PayBillTotalAmt, i).Value
                                Dim PymtAmtPaid As Double = Me.DialogJournalPayBillDataGridView(PayBillPayment, i).Value

                                If PymtAmtPaid > Me.DialogJournalPayBillDataGridView(PayBillAmtDue, i).Value Then
                                    PymtAmtDue = 0.0
                                Else
                                    PymtAmtDue = Me.DialogJournalPayBillDataGridView(PayBillAmtDue, i).Value - PymtAmtPaid
                                End If

                                .StaffID = LoginStaffID
                                .PymtJournalID = Me.DialogJournalPayBillDataGridView(PayBillJID, i).Value
                                MyPayJID = .PymtJournalID

                                .PymtAppliedTo = Me.DialogJournalPayBillDataGridView(PayBillAppTo, i).Value
                                .PymtAmtDue = PymtAmtDue

                                '.PymtCredits = Me.DialogJournalBillPymtDataGridView(PayBillCredits, i).Value

                                'Variables for payment details

                                If .PymtAmtDue > 0 Then
                                    .PymtPaid = False
                                    MyPaid = False
                                Else
                                    .PymtPaid = True
                                    MyPaid = True
                                End If

                                Call PymtSaveDetails(PymtJID, PymtDesc, pymtDated, PymtJNo, PymtOrgnAmt, PymtAmtDue, PymtAmtPaid, PymtBillJID)

                                Call .PymtJournalEdit()

                                'Update the Bill and PO

                                If con.State = ConnectionState.Closed Then con.Open()
                                Dim BillDr As OleDbDataReader = Nothing
                                Dim myBillRows As New OleDbCommand
                                Dim BillQuery As String = ""

                                BillQuery = "SELECT ConvertedJID FROM Journal WHERE JournalID = " & MyPayJID

                                myBillRows.CommandText = BillQuery
                                myBillRows.Connection = con
                                BillDr = myBillRows.ExecuteReader()

                                Dim POID As Integer
                                Do While BillDr.Read()
                                    If Not BillDr("ConvertedJID") Is DBNull.Value Then POID = BillDr("ConvertedJID")
                                    Exit Do
                                Loop

                                If Not BillDr Is Nothing Then If Not BillDr.IsClosed Then BillDr.Close()

                                myBillRows.Dispose()

                                BillQuery = "UPDATE Journal SET Refunded = True" & _
                                                             " WHERE (JournalID = " & MyPayJID & ")"

                                myBillRows.CommandText = BillQuery
                                myBillRows.Connection = con
                                myBillRows.ExecuteNonQuery()
                                myBillRows.Dispose()


                                BillQuery = "UPDATE Journal SET AmtDue = " & PymtAmtDue & _
                                                             " WHERE (JournalID = " & POID & ")"

                                myBillRows.CommandText = BillQuery
                                myBillRows.Connection = con
                                myBillRows.ExecuteNonQuery()
                                myBillRows.Dispose()


                            End If

                        End If

                        i += 1

                    Loop








                    'reset i for use in subsequent codes
                    i = 0
                Catch ex As Exception
                    MessageBox.Show("Error updating Payment: " & ex.Message)
                End Try


            ElseIf _TransType = 22 Then 'Make Refund

                Dim MyrowCount As Integer = Me.MakeRefundDataGridView.RowCount

                i = 0
                Try

                    Do While i < MyrowCount 'i is rowIndex

                        If Me.MakeRefundDataGridView(MakeRefAppTo, i).Value = True Then
                            Dim PymtCheck As Double = Me.MakeRefundDataGridView(MakeRefPayment, i).Value
                            If PymtCheck > 0 Then

                                Dim MyPayJID As Integer = 0
                                Dim PymtJID As Integer = PassedJID
                                Dim pymtDated As Date = Me.MakeRefundDataGridView(MakeRefDated, i).Value
                                Dim PymtDesc As String = Me.MakeRefundDataGridView(MakeRefDesc, i).Value
                                Dim PymtJNo As String = Me.MakeRefundDataGridView(MakeRefJNo, i).Value
                                Dim PymtOrgnAmt As Double = Me.MakeRefundDataGridView(MakeRefTotalAmt, i).Value
                                Dim PymtAmtPaid As Double = Me.MakeRefundDataGridView(MakeRefPayment, i).Value
                                Dim PymtAmtDue As Double = Me.MakeRefundDataGridView(MakeRefAmtDue, i).Value - PymtAmtPaid

                                .StaffID = LoginStaffID
                                .PymtJournalID = Me.MakeRefundDataGridView(MakeRefJID, i).Value
                                MyPayJID = .PymtJournalID

                                .PymtAppliedTo = Me.MakeRefundDataGridView(MakeRefAppTo, i).Value
                                .PymtAmtDue = PymtAmtDue

                                '.PymtCredits = Me.DialogJournalRecvPymtDataGridView(RcvPymtCredits, i).Value

                                'Variables for payment details

                                If .PymtAmtDue > 0 Then
                                    .PymtPaid = False
                                Else
                                    .PymtPaid = True
                                End If

                                Call PymtSaveDetails(PymtJID, PymtDesc, pymtDated, PymtJNo, PymtOrgnAmt, PymtAmtDue, PymtAmtPaid, 0)
                                Call .PymtJournalEdit()

                                If con.State = ConnectionState.Closed Then con.Open()
                                Dim RefDr As OleDbDataReader = Nothing
                                Dim myRefRows As New OleDbCommand
                                Dim RefQuery As String = ""

                                RefQuery = "UPDATE Journal SET Refunded = True" & _
                                                             " WHERE (JournalID = " & MyPayJID & ")"

                                myRefRows.CommandText = RefQuery
                                myRefRows.Connection = con
                                myRefRows.ExecuteNonQuery()

                            End If

                        End If

                        i += 1
                    Loop

                    'reset i for use in subsequent codes
                    i = 0
                Catch ex As Exception
                    MessageBox.Show("Error updating Make Refund: " & ex.Message)
                End Try

            ElseIf _TransType = 23 Then 'Recieve Refund

                Dim MyrowCount As Integer = Me.ReceiveRefundDataGridView.RowCount

                i = 0
                Try

                    Do While i < MyrowCount 'i is rowIndex

                        If Me.ReceiveRefundDataGridView(RcvRefAppTo, i).Value = True Then
                            Dim PymtCheck As Double = Me.ReceiveRefundDataGridView(RcvRefPayment, i).Value
                            If PymtCheck > 0 Then

                                Dim MyPayJID As Integer = 0

                                Dim PymtJID As Integer = PassedJID
                                Dim pymtDated As Date = Me.ReceiveRefundDataGridView(RcvRefDated, i).Value
                                Dim PymtDesc As String = Me.ReceiveRefundDataGridView(RcvRefDesc, i).Value
                                Dim PymtJNo As String = Me.ReceiveRefundDataGridView(RcvRefJNo, i).Value
                                Dim PymtOrgnAmt As Double = Me.ReceiveRefundDataGridView(RcvRefTotalAmt, i).Value
                                Dim PymtAmtPaid As Double = Me.ReceiveRefundDataGridView(RcvRefPayment, i).Value
                                Dim PymtAmtDue As Double = Me.ReceiveRefundDataGridView(RcvRefAmtDue, i).Value - PymtAmtPaid

                                .StaffID = LoginStaffID
                                .PymtJournalID = Me.ReceiveRefundDataGridView(RcvRefJID, i).Value
                                MyPayJID = .PymtJournalID

                                .PymtAppliedTo = Me.ReceiveRefundDataGridView(RcvRefAppTo, i).Value
                                .PymtAmtDue = PymtAmtDue

                                '.PymtCredits = Me.DialogJournalRecvPymtDataGridView(RcvPymtCredits, i).Value

                                'Variables for payment details

                                If .PymtAmtDue > 0 Then
                                    .PymtPaid = False
                                Else
                                    .PymtPaid = True
                                End If

                                Call PymtSaveDetails(PymtJID, PymtDesc, pymtDated, PymtJNo, PymtOrgnAmt, PymtAmtDue, PymtAmtPaid, 0)
                                Call .PymtJournalEdit()

                                If con.State = ConnectionState.Closed Then con.Open()
                                Dim RefDr As OleDbDataReader = Nothing
                                Dim myRefRows As New OleDbCommand
                                Dim RefQuery As String = ""

                                RefQuery = "UPDATE Journal SET Refunded = True" & _
                                                             " WHERE (JournalID = " & MyPayJID & ")"

                                myRefRows.CommandText = RefQuery
                                myRefRows.Connection = con
                                myRefRows.ExecuteNonQuery()

                            End If

                        End If

                        i += 1
                    Loop

                    'reset i for use in subsequent codes
                    i = 0
                Catch ex As Exception
                    MessageBox.Show("Error updating Receive Refund: " & ex.Message)
                End Try

            Else

                If bsGridActive = True And ItmTab Then
                    Call SaveBSOnly(PassedJID)
                End If
                If plGridActive = True And ExpTab Then
                    Call SavePLOnly(PassedJID)
                End If

            End If

            If _TransType = 3 Or _TransType = 5 Or _TransType = 22 Or _TransType = 23 Or _TransType = 14 Then
                'Call procedure to preview the Receipt
                Call ReceiptPreview(PassedJID)
            End If

        End With

        If _TransType = 10 Then

            '  Call PostBankTransfers(PassedJID)

        End If
        'Save the bill
        If Me.DialogJournalBillRecdCheckBox.Checked = True And Me.DialogJournalBillRecdCheckBox.Enabled = True Then
            If _TransType = 2 Or _TransType = 6 Then
                Call CreateBill()
            End If
        End If

        If _TransType = 1 And converted = True Then
            Call ConvertTo(convertedID, PassedJID)
        End If

        'Credit Memo & Debit Memo
        'Credit Memo & Debit Memo
        If _TransType = 11 Or _TransType = 12 Or _TransType = 33 Or valTransTypeID = 33 Or _TransType = 8 Or _TransType = 1 Then

            MyReturnedID = GetCurrentJournalID()

            If _journalID > 0 Then


                'Added for the Quaants
                'Added
                Dim QBal As Double = 0.0
                Dim QuantsBal As Double = 0.0
                Dim QuantsReturned As Double = 0.0
                Dim NoteDoneID As Integer = 0
                Dim k As Integer = 0
                Dim Rws As Integer = Me.DialogJournalBSDataGridView.RowCount
                Do While k < Rws
                    QBal += Me.DialogJournalBSDataGridView(Me.dgvQuanBal.DisplayIndex, k).Value
                    QuantsReturned += Me.DialogJournalBSDataGridView(BSdQuan, k).Value
                    k += 1
                Loop

                QuantsBal = (QBal - QuantsReturned)

                If QuantsBal < 0 Then QuantsBal = 0
                If QuantsBal = 0 Then NoteDoneID = 1 Else NoteDoneID = 0

                If con.State = ConnectionState.Closed Then con.Open()
                Dim CrDr As OleDbDataReader = Nothing
                Dim myCrRows As New OleDbCommand
                Dim CrQuery As String = ""

                CrQuery = "SELECT ConvertedJID FROM Journal WHERE JournalID = " & JournalID

                myCrRows.CommandText = CrQuery
                myCrRows.Connection = con
                CrDr = myCrRows.ExecuteReader()

                Do While CrDr.Read()
                    If Not CrDr("ConvertedJID") Is DBNull.Value Then MyReturnedID = CrDr("ConvertedJID")
                    Exit Do
                Loop

                If Not CrDr Is Nothing Then If Not CrDr.IsClosed Then CrDr.Close()

                myCrRows.Dispose()

                CrQuery = "SELECT JournalID, Credits, BillRecd FROM Journal WHERE JournalID = " & MyReturnedID
                myCrRows.CommandText = CrQuery
                myCrRows.Connection = con
                CrDr = myCrRows.ExecuteReader()

                Dim myRtnJournalID As Integer = 0
                Dim myRtnCredits As Double = 0.0
                Dim myGetRtnBillRecd As Boolean = False
                Do While CrDr.Read()
                    If Not CrDr("JournalID") Is DBNull.Value Then myRtnJournalID = CrDr("JournalID")
                    If Not CrDr("Credits") Is DBNull.Value Then myRtnCredits = CrDr("Credits")
                    If Not CrDr("BillRecd") Is DBNull.Value Then myGetRtnBillRecd = CrDr("BillRecd")
                    Exit Do
                Loop

                If Not CrDr Is Nothing Then If Not CrDr.IsClosed Then CrDr.Close()

                myCrRows.Dispose()

                If _TransType = 11 Then

                    CrQuery = "UPDATE Journal SET Credits = " & (myRtnCredits - (MyPrevCredits + MyDrCrAmt)) & _
                                                ", isReversed = " & True & _
                                                 " WHERE (JournalID = " & MyReturnedID & ")"

                    myCrRows.CommandText = CrQuery
                    myCrRows.Connection = con
                    myCrRows.ExecuteNonQuery()

                    myCrRows.Dispose()

                ElseIf _TransType = 12 Then

                    If myGetRtnBillRecd Then

                        'Get the Bill
                        If Not CrDr Is Nothing Then If Not CrDr.IsClosed Then CrDr.Close()

                        myCrRows.Dispose()

                        CrQuery = "SELECT JournalID, Credits FROM Journal WHERE TransTypeID = 4 And ConvertedJID =" & myRtnJournalID

                        myCrRows.CommandText = CrQuery
                        myCrRows.Connection = con
                        CrDr = myCrRows.ExecuteReader()

                        Dim JBillID As Integer = 0
                        Dim JBillCredits As Double = 0.0

                        Do While CrDr.Read()
                            If Not CrDr("JournalID") Is DBNull.Value Then JBillID = CrDr("JournalID")
                            If Not CrDr("Credits") Is DBNull.Value Then JBillCredits = CrDr("Credits")
                            Exit Do
                        Loop

                        If Not CrDr Is Nothing Then If Not CrDr.IsClosed Then CrDr.Close()

                        myCrRows.Dispose()

                        CrQuery = "UPDATE Journal SET Credits = " & (JBillCredits - (MyPrevCredits + MyDrCrAmt)) & _
                                                    ", NoteDone = " & NoteDoneID & _
                                                     " WHERE (JournalID = " & JBillID & ")"

                        myCrRows.CommandText = CrQuery
                        myCrRows.Connection = con
                        myCrRows.ExecuteNonQuery()

                        myCrRows.Dispose()

                    End If

                    myCrRows.Dispose()

                    CrQuery = "UPDATE Journal SET Credits = " & (myRtnCredits - (MyPrevCredits + MyDrCrAmt)) & _
                                                ", NoteDone = " & NoteDoneID & _
                                                 " WHERE (JournalID = " & MyReturnedID & ")"

                    myCrRows.CommandText = CrQuery
                    myCrRows.Connection = con
                    myCrRows.ExecuteNonQuery()

                    myCrRows.Dispose()
                ElseIf _TransType = 33 Then ' Returned Items

                    CrQuery = "UPDATE Journal SET Credits = " & (0) & _
                                                ", NoteDone = " & NoteDoneID & _
                                                 " WHERE (JournalID = " & MyReturnedID & ")"

                    myCrRows.CommandText = CrQuery
                    myCrRows.Connection = con
                    myCrRows.ExecuteNonQuery()

                    myCrRows.Dispose()

                End If

            Else
                '  If Not _TransType = 33 Then 'Just 11 and 12
                'Not Edited
                If _TransType = 11 Or _TransType = 12 Then Call SetInvPOCredits(MyDrCrAmt, MyReturnedID, PassedJID)

            End If

        End If

        converted = False
        ChkBillRecd = False


        If _TransType = 14 Or _TransType = 2 Or _TransType = 4 Then

            Call PostExpenseLiability(PassedJID)
        End If

        'Added for Printing/ Preview etc

        If _TransType = 1 Or _TransType = 20 Or _TransType = 2 Or _TransType = 6 Or _TransType = 7 Or _TransType = 8 Or _TransType = 11 Or _TransType = 12 Or _TransType = 13 Or _TransType = 14 Or _TransType = 33 Then
            RcV = False
            msPrintMessageBox.PrinterButton.Enabled = True
            msPrintMessageBox.ShowDialog()
            '    msPrintMessageBoxResult = 2

            If msPrintMessageBoxResult = 1 Then
                jisThermalPrint = isThermal

                Call ReceiptPreview(PassedJID)

            ElseIf msPrintMessageBoxResult = 2 Then 'Print

                Dim MyID As Integer = PassedJID
                Dim rptTitle As String
                Dim rptJournNo As String

                Call PrintSetting()
                If PrintSet = True Then 'print settings is True i.e OK

                    MainMDI.StatusLabel.Text = "Printing ..."

                    Me.Cursor = Cursors.WaitCursor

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

                    Select Case _TransType

                        Case 1 'Invoice Customer
                            rptTitle = "Member Incentive"
                            rptJournNo = "Ref No:"
                            MySelectID = valCustomerID
                            TaxStatus = True

                            If isThermal Then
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
                        Case 14
                            If isThermal Then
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


                            Else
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

                            End If
                        Case 13
                            rptTitle = "Employee Item Issuance"
                            rptJournNo = "Issuance No:"
                            MySelectID = valCustomerID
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
                                cryRpt.SetParameterValue("JournalID", MyID)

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
                                cryRpt.SetParameterValue("JournalID", MyID)

                                cryRpt.PrintOptions.PrinterName = PrinterName
                                cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                            End If

                        Case 4 'Receive Bill

                        Case 5 'Recieve Payment

                            Dim frm As New MainMDI
                            frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                            Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & MyID).Length
                            If isThermal > 0 Then

                                'Instantiate the Report
                                Dim cryRpt As New crCustomerPaymentPOS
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
                            Else

                                'Instantiate the Report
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

                            MySelectID = valCustomerID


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

                                cryRpt.PrintOptions.PrinterName = PrinterName
                                cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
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

                                cryRpt.PrintOptions.PrinterName = PrinterName
                                cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
                            End If


                        Case 8 'Cash Sales

                            rptTitle = "Tithes & Offerings Receipt"
                            rptJournNo = "Receipt No:"
                            If valTransTypeID = 33 Then
                                MySelectID = 1

                            Else
                                MySelectID = valCustomerID

                            End If

                            If Not isThermal Then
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

                            End If

                        Case 9 'Bank Deposit


                        Case 10 'Bank Transfer



                        Case 11 'Issue Credit Memo

                            rptTitle = "Contribution Reversal"
                            rptJournNo = "Trans No:"

                            MySelectID = valCustomerID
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
                            End If

                        Case 33
                            rptTitle = "Employee Item Returns"
                            rptJournNo = "Issuance/Return No:"

                            MySelectID = valCustomerID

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

                            rptTitle = "Expense Reversal"
                            rptJournNo = "Trans No:"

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


                        Case 20 'Issue Quotation

                            rptTitle = "Customer Quotation"
                            rptJournNo = "Ref No:"

                            MySelectID = valCustomerID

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

                End If

            End If


        End If

        'Refresh the Stock list
        Call ItemStock.GetStockQuans()

        MainMDI.StatusLabel.Text = "Record Successful Updated"
        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Sub UpdateJBSandJPL(ByVal JID As Integer, ByVal AmtPaid As Double)

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim MyRows As New OleDbCommand
        Dim str As String = ""
        Dim MyStr As String = ""

        Dim ID As Integer = 0
        Dim AmtDue As Double = 0.0
        Dim newAmtDue As Double = 0.0

        'Update Journal BS Table
        If AmtPaid > 0 Then

            str = "SELECT JournalBSID, AmtDue FROM JournalBS WHERE AmtDue > 0 And JournalID = " & JID
            Rows.CommandText = str
            Rows.Connection = con
            dr = Rows.ExecuteReader()
            Do While dr.Read()
                ID = 0
                AmtDue = 0.0
                newAmtDue = 0.0
                If Not dr("JournalBSID") Is DBNull.Value Then ID = dr("JournalBSID")
                If Not dr("AmtDue") Is DBNull.Value Then AmtDue = dr("AmtDue")
                If AmtPaid >= AmtDue Then
                    AmtPaid = (AmtPaid - AmtDue)
                Else
                    newAmtDue = (AmtDue - AmtPaid)
                    AmtPaid = 0
                End If

                MyStr = "UPDATE JournalBS SET AmtDue = " & newAmtDue & _
                                                     ", LastUpdated = '" & Date.Now() & "' WHERE (JournalBSID = " & ID & ")"

                MyRows.CommandText = MyStr
                MyRows.Connection = con
                MyRows.ExecuteNonQuery()
                MyRows.Dispose()

                If AmtPaid <= 0 Then Exit Do

            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            MyRows.Dispose()
            Rows.Dispose()

        End If


        'Update Journal PL Table
        If AmtPaid > 0 Then

            str = "SELECT JournalPLID, AmtDue FROM JournalPL WHERE AmtDue > 0 And JournalID = " & JID
            Rows.CommandText = str
            Rows.Connection = con
            dr = Rows.ExecuteReader()
            Do While dr.Read()
                ID = 0
                AmtDue = 0.0
                newAmtDue = 0.0
                If Not dr("JournalPLID") Is DBNull.Value Then ID = dr("JournalPLID")
                If Not dr("AmtDue") Is DBNull.Value Then AmtDue = dr("AmtDue")
                If AmtPaid >= AmtDue Then
                    AmtPaid = (AmtPaid - AmtDue)
                Else
                    newAmtDue = (AmtDue - AmtPaid)
                    AmtPaid = 0
                End If

                MyStr = "UPDATE JournalPL SET AmtDue = " & newAmtDue & _
                                                     ", LastUpdated = '" & Date.Now() & "' WHERE (JournalPLID = " & ID & ")"

                MyRows.CommandText = MyStr
                MyRows.Connection = con
                MyRows.ExecuteNonQuery()
                MyRows.Dispose()

                If AmtPaid <= 0 Then Exit Do

            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            MyRows.Dispose()
            Rows.Dispose()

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

    Private Sub SavePLOnly(ByVal passedJournalID As Integer)

        'reset i
        i = 0
        Dim acPDescription As String = ""
        Dim acPBSID As Integer = 0 'picks the newBSID
        Dim acPPLID As Integer = 0 'Remains 0
        Dim acPAccountID As Integer = 0 'Picks the act to post to
        Dim acPAmount As Double = 0.0
        Dim acPDrCrID As Integer = 0

        Dim ActivityID As Integer = 1

        Dim newID As Integer = 0 'New PL ID after Saving

        'check how many rows exist, -1 coz there is a blank trailing row
        'Dim rowPLCount As Integer = Me.DialogJournalPLDataGridView.RowCount - 1
        'Dim colPLCount As Integer = Me.DialogJournalPLDataGridView.ColumnCount - 1

        Dim taxID As Integer = 0

        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset

        'NEW CODE BEGINS HERE
        'If _journalID = 0 Then 'New or Clone Record

        Me.DialogJournalPLBindingsource.Filter = "JournalID = " & 0
        Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)

        Try


            Dim JPLID As Integer = 0
            Dim tRows As Integer = 0
            Dim _PLNewRec As Boolean = False

            'Loop for the rows
            For plr = 0 To rowPLCount - 1

                'Declare Variables
                acPDescription = PLCloneArray(plr, 3)
                acPBSID = 0 'Remains
                acPPLID = 0 '0picks the newPLID
                acPAccountID = 0 'Picks the act to post to
                acPAmount = 0.0
                acPDrCrID = 0

                ActivityID = PLCloneArray(plr, 10)

                Dim rows As New OleDbCommand
                Dim BSdr As OleDbDataReader

                If con.State = ConnectionState.Closed Then con.Open()
                Dim Str As String = "SELECT Count(*) AS RowCount FROM JournalPL WHERE JournalPLID = " & PLCloneArray(plr, 0)
                rows.CommandText = Str
                rows.Connection = con
                Dim I As Boolean = False
                BSdr = rows.ExecuteReader()
                tRows = 0

                Do While BSdr.Read()
                    tRows = BSdr("RowCount")
                    Exit Do
                Loop
                If Not BSdr Is Nothing Then If Not BSdr.IsClosed Then BSdr.Close()

                If tRows > 0 Then
                    _PLNewRec = False
                    JPLID = PLCloneArray(plr, 0)
                Else
                    _PLNewRec = True
                    JPLID = 0
                End If

                Dim MyAmtDue As Double = 0.0

                Select Case _TransType
                    Case 1, 2, 4, 7, 11, 12, 20
                        MyAmtDue = (CDec(PLCloneArray(plr, 4)) + CDec(PLCloneArray(plr, 6)))
                End Select

                ''Added Code
                'If Me.InKindCheckBox.Checked Then
                '    If _TransType = 3 Or _TransType = 5 Then
                '        MyAmtDue = (CDec(PLCloneArray(plr, 4)) + CDec(PLCloneArray(plr, 6)))

                '    End If
                'End If
                Call SaveJournalPLSQL(_PLNewRec, _
                                JPLID, _
                                passedJournalID, _
                                PLCloneArray(plr, 3), _
                                PLCloneArray(plr, 4), _
                                PLCloneArray(plr, 5), _
                                PLCloneArray(plr, 6), _
                                PLCloneArray(plr, 2), _
                                PLCloneArray(plr, 7), _
                                PLCloneArray(plr, 10), _
                                False, _
                                _TransType, _
                                MyAmtDue)

                If _PLNewRec = False Then
                    acPPLID = PLCloneArray(plr, 0)
                Else
                    newID = 0
                    newID = GetMyTableNewID("JournalPLID", "JournalPL")
                    acPPLID = newID
                    PLCloneArray(plr, 0) = newID
                End If

                'PL SAVING ENDS HERE


                'SAVE ACT POSTING BEGINS HERE

                If _TransType = 4 Then
                    _Posting = False
                End If

                'Check whether to save to the act posting or not
                If _Posting = True Then

                    Try

                        'Posting for Item's Income Account
                        acPDescription = PLCloneArray(plr, 3)
                        acPAccountID = PLCloneArray(plr, 2) 'Expense act
                        acPAmount = PLCloneArray(plr, 4)
                        TaxableAmt = PLCloneArray(plr, 4)

                        Select Case _TransType
                            Case 12
                                acPDrCrID = 2 'Credit Expense
                            Case Else
                                acPDrCrID = 1 'Debit Expense
                        End Select

                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID)

                        'THE CR STOCK
                        If Me.InKindCheckBox.Checked And CheckAccount() = False Then

                            Dim m As Integer = 0
                            Dim mRow As Integer = Me.DialogJournalPLDataGridView.RowCount

                            '  Do While m < mRow
                            Dim BAmtPayable As Double = 0.0
                            Dim myCurClassID As Integer = 1
                            Dim myDescription As String = ""

                            acPAccountID = 53
                            BAmtPayable = acPAmount
                            myDescription = acPDescription
                            acPDrCrID = 2
                            If mRow > 0 Then
                                Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID)
                            End If


                            Call PymtSaveDetails(PassedJID, "InKindDonation", Date.Today(), RcvPymtJNo, acPAmount, 0, acPAmount, passedJournalID)

                        End If


                        taxID = PLCloneArray(plr, 5)
                        acPAmount = PLCloneArray(plr, 6)
                        If taxID > 0 And acPAmount > 0 Then

                            acPAccountID = 1 'the TaxControl Account
                            If JournTableID = 1 Or JournTableID = 3 Then '1; Customer, 3; Tenant
                                acPDescription = "Memo for tax: output tax on : " & TaxableAmt
                            ElseIf JournTableID = 2 Then
                                acPDescription = "Memo for tax : Input tax on : " & TaxableAmt
                            Else
                                acPDescription = "Memo for Tax on : " & TaxableAmt
                            End If

                            Select Case _TransType

                                Case 12
                                    acPDrCrID = 2 'Credit Expense
                                Case Else
                                    acPDrCrID = 1 'Debit Expense
                            End Select

                            Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID)

                        End If


                    Catch ex As Exception
                        MessageBox.Show("Error updating Act Posting: " & ex.Message)
                    End Try

                End If

                'SAVE ACT POSTING END HERE

            Next 'Move to the next row of the Grid


        Catch ex As Exception
            MessageBox.Show("Error Updating PL: " & ex.Message)
        End Try


    End Sub

    Private Sub SaveBSOnly(ByVal passedJournalID As Integer)

        'reset i
        i = 0

        Dim acPDescription As String = ""
        Dim acPBSID As Integer = 0 'picks the newBSID
        Dim acPPLID As Integer = 0 'Remains 0
        Dim acPAccountID As Integer = 0 'Picks the act to post to
        Dim acPAmount As Double = 0.0
        Dim acPDrCrID As Integer = 0

        Dim ActivityID As Integer = 1
        Dim MinistryID As Integer = 0

        'check how many rows exist, -1 coz there is a blank trailing row
        'Dim rowBSCount As Integer = Me.DialogJournalBSDataGridView.RowCount - 1
        'Dim colBSCount As Integer = Me.DialogJournalBSDataGridView.ColumnCount - 1

        'Dim rowItemsBSCount As Integer = Me.DialogJournalBSDataGridView.RowCount - 1

        Dim taxID As Integer = 0

        'get a new instance of the 'TypedDataSet'
        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset


        '###  NEW SAVE CODE BEGINS HERE  ###

        Dim isNew As Boolean = False 'need to send this to stock update

        If _journalID = 0 Then 'it is a new record, add
            isNew = True
        Else
            isNew = False
        End If

        Try

            'Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
            Me.DialogJournalBSBindingsource.Filter = "JournalID = " & 0
            Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)


            Dim _BSNewRec As Boolean = True
            Dim tRows As Integer = 0
            Dim JBSID As Integer = 0

            'Loop the array to get the items(Starting the first row)

            'Added Code

            For bsr = 0 To rowBSCount - 1

                ActivityID = BSCloneArray(bsr, 14)
                MinistryID = GetActivityMinistryID(ActivityID)

                'Declare Variables
                acPDescription = BSCloneArray(bsr, 4)
                acPBSID = 0 'picks the newBSID
                acPPLID = 0 'Remains 0
                acPAccountID = 0 'Picks the act to post to
                acPAmount = 0.0
                acPDrCrID = 0


                Dim newID As Integer = 0 'New BS ID after Saving
                Dim ItmQuantity As Double = BSCloneArray(bsr, 5)
                JournItmTyp = 0
                JournItmStockInH = 0
                JournItmStockInTrs = 0

                JournItmCOGS = 0
                JournItmIncome = 0
                JournItmCost = 0.0
                JournItmAsset = 0

                If con.State = ConnectionState.Closed Then con.Open()

                Dim BSrows As New OleDbCommand
                Dim BSdr As OleDbDataReader

                Dim Itmrows As New OleDbCommand
                Dim Itmdr As OleDbDataReader

                If con.State = ConnectionState.Closed Then con.Open()
                Dim ItmStr As String = "SELECT * FROM Items WHERE ItemID = " & BSCloneArray(bsr, 3)
                Itmrows.CommandText = ItmStr
                Itmrows.Connection = con
                Itmdr = Itmrows.ExecuteReader()
                'Get the Pending Commissions and Remit Dues
                Dim MyItemName As String = ""
                Dim Cost As Double = 0.0
                Dim OnHand As Double = 0.0
                Dim OnOrder As Double = 0.0
                Dim Min As Double = 0.0
                Dim Max As Double = 0.0

                Do While Itmdr.Read()
                    If Not Itmdr("StockInHandID") Is DBNull.Value Then JournItmStockInH = Itmdr("StockInHandID")
                    If Not Itmdr("StockInTransID") Is DBNull.Value Then JournItmStockInTrs = Itmdr("StockInTransID")
                    If Not Itmdr("COGSAcID") Is DBNull.Value Then JournItmCOGS = Itmdr("COGSAcID")
                    If Not Itmdr("IncAcID") Is DBNull.Value Then JournItmIncome = Itmdr("IncAcID")
                    If Not Itmdr("AssetAcID") Is DBNull.Value Then JournItmAsset = Itmdr("AssetAcID")
                    If Not Itmdr("ItemName") Is DBNull.Value Then MyItemName = Itmdr("ItemName")
                    If Not Itmdr("Cost") Is DBNull.Value Then Cost = Itmdr("Cost")
                    If Not Itmdr("OnHand") Is DBNull.Value Then OnHand = Itmdr("OnHand")
                    If Not Itmdr("OnOrder") Is DBNull.Value Then OnOrder = Itmdr("OnOrder")
                    If Not Itmdr("Min") Is DBNull.Value Then Min = Itmdr("Min")
                    If Not Itmdr("Max") Is DBNull.Value Then Max = Itmdr("Max")
                    If Not Itmdr("ItemTypeID") Is DBNull.Value Then JournItmTyp = Itmdr("ItemTypeID")
                    Exit Do
                Loop

                JournItmCost = Cost * ItmQuantity 'Calculate total cost
                'Check whether the Record Exist
                If con.State = ConnectionState.Closed Then con.Open()
                Dim BSStr As String = "SELECT Count(*) AS RowCount FROM JournalBS WHERE JournalBSID = " & BSCloneArray(bsr, 0)
                BSrows.CommandText = BSStr
                BSrows.Connection = con
                Dim I As Boolean = False
                BSdr = BSrows.ExecuteReader()
                tRows = 0
                Do While BSdr.Read()
                    tRows = BSdr("RowCount")
                    Exit Do
                Loop
                If Not BSdr Is Nothing Then If Not BSdr.IsClosed Then BSdr.Close()

                If tRows > 0 Then
                    _BSNewRec = False
                    JBSID = BSCloneArray(bsr, 0)
                Else
                    _BSNewRec = True
                    JBSID = 0
                End If

                BSCloneArray(bsr, 11) = JournItmIncome

                Dim MyAmtDue As Double = 0.0
                Select Case _TransType
                    Case 1, 2, 4, 7, 11, 12, 20
                        MyAmtDue = (CDec(BSCloneArray(bsr, 7)) + CDec(BSCloneArray(bsr, 9)))
                End Select

                Dim myDrCrID As Integer = 0
                myDrCrID = _JDCrDrID

                ''
                SaveJournalBSSQL(_BSNewRec, _
                            JBSID, _
                            passedJournalID, _
                            BSCloneArray(bsr, 3), _
                            BSCloneArray(bsr, 4), _
                            BSCloneArray(bsr, 5), _
                            BSCloneArray(bsr, 6), _
                            BSCloneArray(bsr, 7), _
                            BSCloneArray(bsr, 8), _
                            BSCloneArray(bsr, 9), _
                             JournItmIncome, _
                           myDrCrID, _
                            _TransType, _
                            BSCloneArray(bsr, 14), _
                            False, _
                            MyAmtDue)

                If _BSNewRec = False Then
                    acPBSID = BSCloneArray(bsr, 0)
                Else

                    newID = 0
                    newID = GetMyTableNewID("JournalBSID", "JournalBS")

                    'MessageBox.Show(newID.ToString)

                    acPBSID = newID
                    BSCloneArray(bsr, 0) = newID

                End If


                'BS SAVING ENDS HERE
                ''*****************************************************************

                'ACT POSTING BEGINS HERE
                'Check whether the Transaction is  supposed to post

                If _TransType = 4 Then
                    _Posting = False
                End If


                If Not Me.InKindCheckBox.Checked Then

                    If _Posting = True Then

                        Select Case _TransType

                            Case 1, 8  'Invoice(1)/Cash Sale(8)

                                If JournItmTyp = 1 Then '1:Servic;  

                                    'Posting for Item's Income Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Income ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 2 'Credit Income Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)
                                    'Other Posting takes place in stock Update Procedure

                                End If

                                If JournItmTyp = 3 Then '3:Non-Stock;

                                    'Posting for Item's Income Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmAsset 'Asset Account
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 2 'Credit Asset
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    'Other Posting takes place in stock Update Procedure

                                End If

                                If JournItmTyp = 4 Then '4: Other Charge

                                    'Posting for Item's Income Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Income ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 2 'Credit Income Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                End If

                                If JournItmTyp = 5 Or JournItmTyp = 6 Then 'Discount and Payments
                                    'Posting for the Main Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Ac Recievable
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 2 'Cr Ac Recievable/Bank
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, valAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    'Posting for Item's Expense Account/Bank Act for Payments
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Expense ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 1 'Debit Expense Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                End If

                                If JournItmTyp = 7 Then 'Group Items

                                    Dim ItemID As Integer = BSCloneArray(bsr, 3)
                                    Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
                                    Dim MyGrpRow As MainDataSet.ItemGroupRow
                                    Dim GrpArray As Array = Me.MyDataSet.ItemGroup.Select("GroupID = " & ItemID)
                                    For Each MyGrpRow In GrpArray

                                        Dim grpAmt As Double = 0.0
                                        Dim grpTAmt As Double = 0.0
                                        Dim ItmInGrpID As Integer = MyGrpRow.itemInGroupID

                                        'Get the Item of the Item in the Group
                                        Dim ItmIngrpRow As MainDataSet.ItemsRow
                                        ItmIngrpRow = Me.MyDataSet.Items.FindByItemID(ItmInGrpID)
                                        Dim ItmTypInGrp As Integer = ItmIngrpRow.ItemTypeID
                                        Dim grpItemName As String = ItmIngrpRow.ItemName

                                        Dim grpQuan As Double = MyGrpRow.Quantity
                                        Dim grpRate As Double = ItmIngrpRow.SalePrice
                                        Dim grpTaxID As Integer = MyGrpRow.Tax
                                        Dim grpTaxRate As Double = 0.0 '% value
                                        Dim grpIncActID As Integer = ItmIngrpRow.IncAcID

                                        'Get the tax Rates
                                        Dim grpTaxRow As MainDataSet.TaxCodeRow
                                        grpTaxRow = Me.MyDataSet.TaxCode.FindByTaxID(grpTaxID)
                                        Dim grpTRate As Double = grpTaxRow.Rate
                                        If grpTRate = 0 Then
                                            grpTaxRate = 0.0
                                        Else
                                            grpTaxRate = grpTRate / 100
                                        End If

                                        grpAmt = grpRate * grpQuan
                                        grpTAmt = grpAmt * grpTaxRate

                                        Select Case ItmTypInGrp

                                            Case 1, 3 '1:Service; 3: Non-Stock

                                                'Post the BS Item

                                                'Posting for Item's Income Account
                                                acPDescription = BSCloneArray(bsr, 4)
                                                acPAccountID = grpIncActID 'Income ac
                                                acPAmount = grpAmt
                                                acPDrCrID = 2 'Credit Income Ac
                                                Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                                'Post the Tax Item

                                            Case 2 'Stock

                                                'Update item Stock

                                                Dim ItID As Integer = ItmInGrpID
                                                Dim ttp As Integer = _TransType
                                                Dim Desc As String = BSCloneArray(bsr, 4)
                                                Dim Qn As Double = grpQuan
                                                Dim Rt As Double = grpRate
                                                Dim dtd As Date = DialogJournalDatedDateTimePicker.Value
                                                rtnJID = 0

                                                Dim rtnBSID As Integer = BSCloneArray(bsr, 0) 'TODO: Get the correct BSID
                                                Dim PreVal As Double = 0
                                                If Not PrevDrCrMemoUnits Is Nothing Then PreVal = PrevDrCrMemoUnits(bsr)

                                                Call ItemsValuation(ItID, Qn, Rt, ttp, isNew, acPBSID, dtd, passedJournalID, rtnJID, rtnBSID, PreVal, Desc, False)

                                        End Select

                                        'Post the Tax Item
                                        acPDrCrID = 2 'Credit Tax control A/C
                                        acPDescription = grpItemName & ": output tax on : " & grpAmt
                                        acPAccountID = 1
                                        acPAmount = grpTAmt
                                        If grpTAmt > 0 Then

                                            Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                        End If

                                    Next

                                End If

                            Case 11  'Credit Memo


                                If JournItmTyp = 1 Or JournItmTyp = 3 Then '1:Servic; 3:Non-Stock; 

                                    'Posting for Item's Income Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Income ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 1 'Debit Income Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    'Other Posting takes place in stock Update Procedure

                                End If

                                If JournItmTyp = 4 Then '4: Other Charge

                                    'Posting for Item's Income Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Income ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 1 'Debit Income Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                End If

                                If JournItmTyp = 5 Or JournItmTyp = 6 Then 'Discount

                                    'Posting for the Main Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Ac Recievable
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 1 'Debit Ac Recievable/Bank
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, valAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    'Posting for Item's Expense Account/Bank Act for Payments
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Expense ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 2 'Credit Expense Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                End If



                                If JournItmTyp = 7 Then 'Group Items

                                    Dim ItemID As Integer = BSCloneArray(bsr, 3)
                                    Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
                                    Dim MyGrpRow As MainDataSet.ItemGroupRow
                                    Dim GrpArray As Array = Me.MyDataSet.ItemGroup.Select("GroupID = " & ItemID)
                                    For Each MyGrpRow In GrpArray

                                        Dim grpAmt As Double = 0.0
                                        Dim grpTAmt As Double = 0.0
                                        Dim ItmInGrpID As Integer = MyGrpRow.itemInGroupID

                                        'Get the Item of the Item in the Group
                                        Dim ItmIngrpRow As MainDataSet.ItemsRow
                                        ItmIngrpRow = Me.MyDataSet.Items.FindByItemID(ItmInGrpID)
                                        Dim ItmTypInGrp As Integer = ItmIngrpRow.ItemTypeID
                                        Dim grpItemName As String = ItmIngrpRow.ItemName

                                        Dim grpQuan As Double = MyGrpRow.Quantity
                                        Dim grpRate As Double = ItmIngrpRow.SalePrice
                                        Dim grpTaxID As Integer = MyGrpRow.Tax
                                        Dim grpTaxRate As Double = 0.0 '% value
                                        Dim grpIncActID As Integer = ItmIngrpRow.IncAcID
                                        Dim grpAssetActID As Integer = ItmIngrpRow.AssetAcID

                                        'Get the tax Rates
                                        Dim grpTaxRow As MainDataSet.TaxCodeRow
                                        grpTaxRow = Me.MyDataSet.TaxCode.FindByTaxID(grpTaxID)
                                        Dim grpTRate As Double = grpTaxRow.Rate
                                        If grpTRate = 0 Then
                                            grpTaxRate = 0.0
                                        Else
                                            grpTaxRate = grpTRate / 100
                                        End If

                                        grpAmt = grpRate * grpQuan
                                        grpTAmt = grpAmt * grpTaxRate

                                        Select Case ItmTypInGrp

                                            Case 1, 3 '1:Service; 3: Non-Stock

                                                'Post the BS Item

                                                'Posting for Item's Income Account
                                                acPDescription = BSCloneArray(bsr, 4)
                                                If ItmTypInGrp = 1 Then
                                                    acPAccountID = grpIncActID 'Income ac
                                                ElseIf ItmTypInGrp = 3 Then
                                                    grpAssetActID = grpAssetActID
                                                End If
                                                acPAmount = grpAmt
                                                acPDrCrID = 2 'Credit Income Ac/Asset
                                                Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                                'Post the Tax Item

                                            Case 2 'Stock

                                                'Posting for Item's Income Account
                                                acPDescription = BSCloneArray(bsr, 4)
                                                acPAccountID = grpIncActID 'Income ac
                                                acPAmount = grpAmt
                                                acPDrCrID = 1 'Debit Income Ac
                                                Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                                'Update item Stock

                                                Dim ItID As Integer = ItmInGrpID
                                                Dim ttp As Integer = _TransType
                                                Dim Desc As String = BSCloneArray(bsr, 4)
                                                Dim Qn As Double = grpQuan
                                                Dim Rt As Double = grpRate
                                                Dim dtd As Date = DialogJournalDatedDateTimePicker.Value
                                                rtnJID = 0

                                                Dim rtnBSID As Integer = BSCloneArray(bsr, 0) 'TODO: Get the correct BSID
                                                Dim PreVal As Double = 0
                                                If Not PrevDrCrMemoUnits Is Nothing Then PreVal = PrevDrCrMemoUnits(bsr)

                                                Call ItemsValuation(ItID, Qn, Rt, ttp, isNew, acPBSID, dtd, passedJournalID, rtnJID, rtnBSID, PreVal, Desc, False)

                                        End Select

                                        'Post the Tax Item
                                        acPDrCrID = 1 'Debit Tax control A/C
                                        acPDescription = grpItemName & ": output tax on : " & grpAmt
                                        acPAccountID = 1
                                        acPAmount = grpTAmt
                                        If grpTAmt > 0 Then

                                            Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                        End If

                                    Next

                                End If


                                If JournItmTyp = 2 Then 'Stock-Part

                                    'Posting for Item's Income Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Income ac
                                    acPAmount = BSCloneArray(bsr, 7) 'SP
                                    acPDrCrID = 1 'Debit Income Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                End If

                                ''SUPPLIER
                            Case 2, 6, 14  'PO, Bill, Item Receipt, Cash Purchases

                                If JournItmTyp = 1 Then 'Service

                                ElseIf JournItmTyp = 2 Then 'Stock-Part

                                    If Me.InKindCheckBox.Checked Then
                                        Delivered = True
                                    End If
                                    If Delivered = True Then

                                        'Stock Account details
                                        acPDescription = BSCloneArray(bsr, 4)
                                        acPAccountID = JournItmStockInH 'Stock in Hand ac
                                        acPAmount = BSCloneArray(bsr, 7)
                                        acPDrCrID = 1 'Debit Stock in Hand Ac
                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    Else

                                        'Stock Account details
                                        acPDescription = BSCloneArray(bsr, 4)
                                        acPAccountID = JournItmStockInTrs 'Stock in Transit ac
                                        acPAmount = BSCloneArray(bsr, 7)
                                        acPDrCrID = 1 'Debit Stock in Transit Ac
                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    End If

                                ElseIf JournItmTyp = 3 Then 'Company Asset

                                    'Stock Account details
                                    acPDescription = BSCloneArray(bsr, 3)
                                    acPAccountID = JournItmAsset 'Asset Account
                                    acPAmount = BSCloneArray(bsr, 6)
                                    acPDrCrID = 1 'Debit Asset Account
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount)

                                End If


                            Case 12  'Debit Note 

                                If JournItmTyp = 1 Then 'Service

                                ElseIf JournItmTyp = 2 Then 'Stock-Part

                                    'Check the delivery Notification
                                    If Delivered = True Then

                                        'Stock Account details
                                        acPDescription = BSCloneArray(bsr, 4)
                                        acPAccountID = JournItmStockInH 'Stock In hand Account
                                        acPAmount = BSCloneArray(bsr, 7) 'cost
                                        acPDrCrID = 2 'Credit Stock in hand Ac
                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)
                                    Else 'Not Delivered

                                        'Stock Account details
                                        acPDescription = BSCloneArray(bsr, 4)
                                        acPAccountID = JournItmStockInTrs 'Stock in transit Account
                                        acPAmount = BSCloneArray(bsr, 7) 'cost
                                        acPDrCrID = 2 'Credit Stock in Trasnit Ac
                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    End If


                                ElseIf JournItmTyp = 3 Then 'Company Asset

                                    'Stock Account details
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmAsset 'Asset Account
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 2 'Credit Asset Account
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                End If

                            Case 21  'Cheque

                                If JournItmTyp = 1 Then 'Service

                                    'Posting for Item's Income Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Income ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 1 'Debit Income Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                ElseIf JournItmTyp = 2 Then 'Stock-Part

                                    'Stock Account details
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmStockInH 'Stock ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 1 'Debit Stock Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                End If

                        End Select

                        'posting the TAX
                        taxID = BSCloneArray(bsr, 8)
                        acPAmount = BSCloneArray(bsr, 9)
                        If taxID > 0 And acPAmount > 0 Then

                            acPAccountID = 1 'the TaxControl Account
                            If JournTableID = 1 Or JournTableID = 3 Then '1; Customer, 3; Tenant
                                acPDescription = MyItemName & "; output tax on : " & BSCloneArray(bsr, 7)
                            ElseIf JournTableID = 2 Then
                                acPDescription = MyItemName & "; Input tax on : " & BSCloneArray(bsr, 7)
                            Else
                                acPDescription = MyItemName & "; Tax on : " & BSCloneArray(bsr, 7)
                            End If

                            Select Case _TransType

                                Case 1, 8, 12 'Invoice, Cash Sale, Debit Memo

                                    If JournItmTyp = 5 Or JournItmTyp = 6 Then 'Discount
                                        acPDrCrID = 1 'Debit Tax control A/C

                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, valAccountID, 2, acPAmount, ActivityID, MinistryID)

                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    ElseIf JournItmTyp = 1 Or JournItmTyp = 2 Or JournItmTyp = 3 Or JournItmTyp = 4 Then

                                        acPDrCrID = 2 'Credit Tax control A/C

                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    End If

                                Case 2, 6, 11, 14 'PO, item Receipt, Credit Memo,Cash Purchase
                                    If JournItmTyp = 5 Or JournItmTyp = 6 Then 'Discount
                                        acPDrCrID = 2 'Credit Tax control A/C

                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, valAccountID, 1, acPAmount, ActivityID, MinistryID)

                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    ElseIf JournItmTyp = 1 Or JournItmTyp = 2 Or JournItmTyp = 3 Or JournItmTyp = 4 Then
                                        acPDrCrID = 1 'Debit Tax control A/C

                                        Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                    End If

                            End Select

                        End If

                    End If

                Else 'CHECKED IN KIND
                    If _Posting = True Then

                        Select Case _TransType

                            Case 5 'Invoice(1)/Cash Sale(8) 'Pay In Kind Too

                                If JournItmTyp = 1 Then '1:Servic;  

                                    'Posting for Item's Income Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Income ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 1 'Credit Income Ac

                                    acPDescription = acPDescription & " - " & "In-Kind Donation/Service"
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)
                                    'Other Posting takes place in stock Update Procedure

                                    'Debit InkInd
                                    acPAccountID = 53 'Income ac
                                    acPDrCrID = 2 'Credit Income Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                End If

                            Case 3 'PayInKind Service

                                If JournItmTyp = 1 Then '1:Servic;  

                                    'Posting for Item's Income Account
                                    acPDescription = BSCloneArray(bsr, 4)
                                    acPAccountID = JournItmIncome 'Income ac
                                    acPAmount = BSCloneArray(bsr, 7)
                                    acPDrCrID = 2 'Credit Income Ac

                                    acPDescription = acPDescription & " " & "In-Kind Service"
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)
                                    'Other Posting takes place in stock Update Procedure

                                    'Debit InkInd
                                    acPAccountID = 54 'Income ac
                                    acPDrCrID = 1 'Credit Income Ac
                                    Call AcPostSave(passedJournalID, acPBSID, acPPLID, acPDescription, acPAccountID, acPDrCrID, acPAmount, ActivityID, MinistryID)

                                End If

                        End Select

                    End If


                End If
                ''ACT POSTING ENDS HERE

            Next 'Move to the next row

        Catch ex As Exception
            MessageBox.Show("Error Creating BS: " & ex.Message)
        End Try


        'Only; 1:Invoice, 2:PO, 8:Cash Sales, 11:Credit Memo, 12:Debit Memo, 14:Cash Purchase

        'For ritm As Integer = 0 To bsr - 1
        For bsr = 0 To rowBSCount - 1

            Dim ItID As Integer = BSCloneArray(bsr, 3)
            Dim ttp As Integer = _TransType
            Dim Desc As String = BSCloneArray(bsr, 4)
            Dim Qn As Double = BSCloneArray(bsr, 5)
            Dim Rt As Double = BSCloneArray(bsr, 6)
            acPBSID = BSCloneArray(bsr, 0)

            Dim dtd As Date = DialogJournalDatedDateTimePicker.Value
            'Calling Items Valuation procedure
            If _TransType = 11 Or _TransType = 12 Then
                rtnJID = GetCurrentJournalID()
            End If

            Dim rtnBSID As Integer = BSCloneArray(bsr, 0) 'TODO: Get the correct BSID
            Dim PreVal As Double = 0
            If Not PrevDrCrMemoUnits Is Nothing Then PreVal = PrevDrCrMemoUnits(bsr)


            Select Case _TransType

                Case 1, 2, 6, 8, 11, 12, 13, 14
                    Call ItemsValuation(ItID, Qn, Rt, ttp, isNew, acPBSID, dtd, passedJournalID, rtnJID, rtnBSID, PreVal, Desc, False)
            End Select

            'Added CoedA

            If Me.InKindCheckBox.Checked Then
                If _TransType = 3 Or _TransType = 5 Then
                    Dim KindAccID As Integer = GetCurrentAccountID()
                    Call ItemsValuation(ItID, Qn, Rt, ttp, isNew, acPBSID, dtd, passedJournalID, rtnJID, rtnBSID, PreVal, Desc, True, KindAccID)
                End If
            End If
        Next

        '###  NEW SAVE CODE ENDS HERE  ###

    End Sub

    Private Sub UpdateJournal(ByVal JornID As Integer)

        If con.State = ConnectionState.Closed Then con.Open()
        Dim rows As New OleDbCommand
        Dim mystr As String = "UPDATE AcPosting SET JournalBSID =  WHERE JournalID = " & JornID
        rows.CommandText = mystr
        rows.Connection = con
        rows.ExecuteNonQuery()

    End Sub


    Private Sub SetInvPOCredits(ByVal MyAmt As Double, ByVal MyID As Integer, ByVal PassdJID As Integer)

        Dim NewCreditAmt As Double = MyAmt
        Dim NewAmtDue As Double = 0.0
        Dim NewPaid As Boolean = False
        Dim IsRef As Boolean = False

        Dim myAmtDue As Double = 0.0
        Dim myBillAmtDue As Double = 0.0
        Dim myCredits As Double = 0.0
        Dim myBillCredits As Double = 0.0
        Dim myRefundable As Boolean = False
        Dim myBillRecd As Boolean = False


        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader = Nothing
        Dim myRows As New OleDbCommand
        Dim Query As String = ""

        Query = "SELECT AmtDue, Credits, Refundable, BillRecd FROM Journal WHERE JournalID = " & MyID

        myRows.CommandText = Query
        myRows.Connection = con
        dr = myRows.ExecuteReader()

        Do While dr.Read()
            If Not dr("AmtDue") Is DBNull.Value Then myAmtDue = dr("AmtDue")
            If Not dr("Credits") Is DBNull.Value Then myCredits = dr("Credits")
            If Not dr("Refundable") Is DBNull.Value Then myRefundable = dr("Refundable")
            If Not dr("BillRecd") Is DBNull.Value Then myBillRecd = dr("BillRecd")
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        myRows.Dispose()

        If _TransType = 11 Then 'Credit Note

            If Not myRefundable Then
                IsRef = False
                Dim myNewAmtDue As Double = (myAmtDue - MyAmt)
                If myNewAmtDue < 0 Then myNewAmtDue = 0

                If con.State = ConnectionState.Closed Then con.Open()
                Query = "UPDATE Journal SET AmtDue = " & myNewAmtDue & _
                                             ", Credits = " & (myCredits + MyAmt) & _
                                             ", ConvertedJID = " & MyID & _
                                             ", isReversed = " & True & _
                                             " WHERE (JournalID = " & MyID & ")"

                myRows.CommandText = Query
                myRows.Connection = con
                myRows.ExecuteNonQuery()

                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                myRows.Dispose()

            Else 'Invoice is paid some amount

                'Get the Invoice Amt Due
                If MyAmt = myAmtDue Then
                    NewCreditAmt = 0.0
                    NewAmtDue = 0.0
                    NewPaid = True
                    IsRef = False

                ElseIf MyAmt > myAmtDue Then
                    NewCreditAmt = MyAmt - myAmtDue
                    NewAmtDue = 0.0
                    NewPaid = True
                    IsRef = True 'Refund the New Credit Amt

                ElseIf MyAmt < myAmtDue Then
                    NewCreditAmt = 0.0
                    NewAmtDue = myAmtDue - MyAmt
                    NewPaid = False
                    IsRef = False

                End If

                myRows.Dispose()

                If con.State = ConnectionState.Closed Then con.Open()
                Query = "UPDATE Journal SET AmtDue = " & NewAmtDue & _
                                             ", Paid = " & NewPaid & _
                                             " WHERE (JournalID = " & MyID & ")"

                myRows.CommandText = Query
                myRows.Connection = con
                myRows.ExecuteNonQuery()

            End If


        ElseIf _TransType = 12 Then 'Debit Note

            If myBillRecd = True Then
                'find the bill
                Dim BillID As Integer = 0
                If con.State = ConnectionState.Closed Then con.Open()

                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                myRows.Dispose()

                Query = "SELECT JournalID, Refundable, AmtDue , Credits FROM Journal WHERE TransTypeID = 4 And ConvertedJID =" & MyID

                myRows.CommandText = Query
                myRows.Connection = con
                dr = myRows.ExecuteReader()
                Do While dr.Read()
                    If Not dr("JournalID") Is DBNull.Value Then BillID = dr("JournalID")
                    If Not dr("Refundable") Is DBNull.Value Then myRefundable = dr("Refundable")
                    If Not dr("AmtDue") Is DBNull.Value Then myBillAmtDue = dr("AmtDue")
                    If Not dr("Credits") Is DBNull.Value Then myBillCredits = dr("Credits")
                    Exit Do
                Loop
                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                myRows.Dispose()

                If Not myRefundable Then
                    IsRef = False
                    'Update PO
                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                    myRows.Dispose()

                    If con.State = ConnectionState.Closed Then con.Open()
                    Query = "UPDATE Journal SET AmtDue = " & (myAmtDue - MyAmt) & _
                                                 ", Credits = " & (myCredits + MyAmt) & _
                                                 " WHERE (JournalID = " & MyID & ")"

                    myRows.CommandText = Query
                    myRows.Connection = con
                    myRows.ExecuteNonQuery()

                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                    myRows.Dispose()

                    'Update Bill
                    If con.State = ConnectionState.Closed Then con.Open()
                    Query = "UPDATE Journal SET AmtDue = " & (myBillAmtDue - MyAmt) & _
                                                 ", Credits = " & (myBillCredits + MyAmt) & _
                                                 " WHERE (JournalID = " & BillID & ")"

                    myRows.CommandText = Query
                    myRows.Connection = con
                    myRows.ExecuteNonQuery()

                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                    myRows.Dispose()

                Else 'Bill is Paid some Amount

                    'Get the Bills Amt Due
                    If MyAmt = myAmtDue Then
                        NewCreditAmt = 0.0
                        NewAmtDue = 0.0
                        NewPaid = True
                        IsRef = False
                    ElseIf MyAmt > myAmtDue Then
                        NewCreditAmt = MyAmt - myAmtDue
                        NewAmtDue = 0.0
                        NewPaid = True
                        IsRef = True 'Refund the New Credit Amt
                    ElseIf MyAmt < myAmtDue Then
                        NewCreditAmt = 0.0
                        NewAmtDue = myAmtDue - MyAmt
                        NewPaid = False
                        IsRef = False
                    End If

                    'Update PO
                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                    myRows.Dispose()

                    If con.State = ConnectionState.Closed Then con.Open()
                    Query = "UPDATE Journal SET AmtDue = " & NewAmtDue & _
                                                 ", Paid = " & NewPaid & _
                                                 " WHERE (JournalID = " & MyID & ")"

                    myRows.CommandText = Query
                    myRows.Connection = con
                    myRows.ExecuteNonQuery()

                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                    myRows.Dispose()

                    'Update Bill
                    If con.State = ConnectionState.Closed Then con.Open()
                    Query = "UPDATE Journal SET AmtDue = " & NewAmtDue & _
                                                 ", Paid = " & NewPaid & _
                                                 " WHERE (JournalID = " & BillID & ")"

                    myRows.CommandText = Query
                    myRows.Connection = con
                    myRows.ExecuteNonQuery()

                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                    myRows.Dispose()

                End If

            Else
                IsRef = False
                'Update PO
                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                myRows.Dispose()

                If con.State = ConnectionState.Closed Then con.Open()
                Query = "UPDATE Journal SET AmtDue = " & (myAmtDue - MyAmt) & _
                                             ", Credits = " & (myCredits + MyAmt) & _
                                             " WHERE (JournalID = " & MyID & ")"

                myRows.CommandText = Query
                myRows.Connection = con
                myRows.ExecuteNonQuery()

                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                myRows.Dispose()

            End If

        End If


        'Update the Cr/Dr Memo
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        myRows.Dispose()

        If con.State = ConnectionState.Closed Then con.Open()
        Query = "UPDATE Journal SET Refundable = " & IsRef & _
                                     ", AmtDue = " & NewCreditAmt & _
                                     ", isReversed = " & True & _
                                     " WHERE (JournalID = " & PassdJID & ")"

        myRows.CommandText = Query
        myRows.Connection = con
        myRows.ExecuteNonQuery()

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        myRows.Dispose()


    End Sub

    Private Sub ConvertTo(ByVal MyID As Integer, ByVal JID As Integer)

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader = Nothing
        Dim myRows As New OleDbCommand
        Dim Query As String = ""

        Query = "UPDATE Journal SET Converted = True, ConvertedJID = " & JID & " WHERE (JournalID = " & MyID & ")"

        myRows.CommandText = Query
        myRows.Connection = con
        myRows.ExecuteNonQuery()

        Dim CurNam As String = "JournalList"
        For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
            If ChildForm.Name = CurNam Then
                ChildForm.Close()
            End If
        Next

    End Sub

    Private Sub CreateBill()

        If con.State = ConnectionState.Closed Then con.Open()

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try

            Dim NewRows As New OleDbCommand

            Dim myMemo As String = "Bill Created on " & Date.Today()
            Dim mycredits As Double = 0.0
            Dim myRefunded As Boolean = False
            Dim myPaid As Boolean = False

            If NewAmtD = 0.0 Then
                myPaid = True
                myRefunded = True
            Else
                myRefunded = False
                myPaid = False
            End If

            If WithCredits = True Then
                mycredits = CreditsUsed
            Else
                mycredits = MyPOCredits
            End If

            Dim Query As String = "INSERT INTO Journal(Dated, DateDue, JournalNo, PONo, ChequeNo, TransTypeID, AccountID, UnDepositedGrp, DepositedTo, ActDepositedTo, DrCrID, TotalAmt, ProviderID, CustomerID, TenantID, LandLordID, AmountPaid, Balance, AmtDue, Credits, CreditsBF, Payment, NameID, [TableID], TableName, ClassID, PymtMethodID, Address, [Memo], CustMsg, BillRecd, Billed, Credit, InclVAT, ToBePrinted, Undeposited, Delivered, Paid, Void, Refundable, Refunded, Reconciled, Opening, Posted, Active, FYClosed, ConvertedJID, Converted, ExchangeRate, CurrencyID, StaffID, Locked, SlipID, CompanyID, LastUpdated) VALUES('" & Date.Today() & "', '" & Date.Today() & "', """ & bRefNo & """, """ & bPONo & """, ' ', " & 4 & ", " & bAccountID & ", " & False & ", " & False & ", " & 0 & ", " & 1 & ", " & bTotalAmt & ", " & bSupplierID & ", " & 0 & ", " & 0 & ", " & 0 & ", " & 0 & ", " & 0 & ", " & NewAmtD & ", " & mycredits & ", " & 0.0 & ", " & 0 & ", " & bSupplierID & ", " & 2 & ", 'Supplier', " & bClassID & ", " & 0 & ", """ & bAddress & """, """ & myMemo & """, ' ', " & False & ", " & False & ", " & False & ", " & False & ", " & False & ", " & False & ", " & bDelivered & ", " & myPaid & ", " & False & ", " & False & ", " & myRefunded & ", " & False & ", " & False & ", " & False & ", " & True & ", " & False & ", " & bPOID & ", " & False & ", " & ExRate & ", " & 1 & ", " & LoginStaffID & ", " & False & ", " & 0 & "," & MyCompanyID & ", '" & Date.Today() & "')"

            NewRows.CommandText = Query
            NewRows.Connection = con
            NewRows.ExecuteNonQuery()

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        'Dim m_TypedDataSet As New TypedDataset
        'm_TypedDataSet = New TypedDataset

        If con.State = ConnectionState.Open Then con.Close()
        Dim MyNewID As Integer = GetMyTableNewID("JournalID", "Journal")

        If con.State = ConnectionState.Open Then con.Close()
        Dim newSerial As String = TransactionSerialGen(MyNewID, 4)

        'Updated PL & BS
        Call BillBS(MyNewID)
        Call BillPL(MyNewID)

    End Sub

    Private Sub BillBS(ByVal JID As Integer)

        'reset i
        i = 0

        Dim RecAffected As Integer = 0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try

            For Me.bsr = 0 To rowBSCount - 1

                Dim AmtDue As Double = 0

                AmtDue = (CDec(BSCloneArray(bsr, 7)) + CDec(BSCloneArray(bsr, 9)))

                Dim Rows As New OleDbCommand("INSERT INTO JournalBS (" & _
                                             "JournalID," & _
                                             "ItemID," & _
                                             "Description," & _
                                             "Quan," & _
                                             "Rate," & _
                                             "Amount," & _
                                             "TaxID," & _
                                             "TaxAmt," & _
                                             "AccountID," & _
                                             "DrCrID," & _
                                             "ActivityID," & _
                                             "Reconciled," & _
                                             "TransTypeID," & _
                                             "AmtDue," & _
                                             "LastUpdated)" & _
                                             " VALUES (" & JID & ", " & _
                                             BSCloneArray(bsr, 3) & ", '" & _
                                             BSCloneArray(bsr, 4) & "', '" & _
                                             BSCloneArray(bsr, 5) & "', """ & _
                                             BSCloneArray(bsr, 6) & """, " & _
                                             BSCloneArray(bsr, 7) & ", " & _
                                             BSCloneArray(bsr, 8) & ", " & _
                                             BSCloneArray(bsr, 9) & ", " & _
                                             BSCloneArray(bsr, 10) & ", " & _
                                             BSCloneArray(bsr, 11) & ", " & _
                                             BSCloneArray(bsr, 14) & ", " & _
                                             False & ", " & _
                                             4 & ", " & _
                                             AmtDue & ", '" & _
                                            Date.Now() & "')", NewCon)

                Rows.ExecuteNonQuery()

            Next

        Catch ex As Exception
            MessageBox.Show("Error Creating Bill BS: " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

    Private Sub BillPL(ByVal JID As Integer)

        'reset i
        i = 0

        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset

        Dim RecAffected As Integer = 0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try

            For Me.plr = 0 To rowPLCount - 1

                Dim AmtDue As Double = 0

                AmtDue = (CDec(PLCloneArray(plr, 4)) + CDec(PLCloneArray(plr, 6)))

                Dim Rows As New OleDbCommand("INSERT INTO JournalPL (" & _
                                             "JournalID, " & _
                                             "Description, " & _
                                             "Amount, " & _
                                             "TaxID, " & _
                                             "TaxAmt, " & _
                                             "AccountID, " & _
                                             "DrCrID, " & _
                                             "ActivityID, " & _
                                             "Reconciled, " & _
                                             "TransTypeID, " & _
                                             "AmtDue, " & _
                                             "LastUpdated)" & _
                                             " VALUES (" & JID & ", """ & _
                                             PLCloneArray(plr, 3) & """, " & _
                                             PLCloneArray(plr, 4) & ", " & _
                                             PLCloneArray(plr, 5) & ", " & _
                                             PLCloneArray(plr, 6) & ", " & _
                                             PLCloneArray(plr, 2) & ", " & _
                                             PLCloneArray(plr, 7) & ", " & _
                                             PLCloneArray(plr, 10) & ", " & _
                                             False & ", " & _
                                             4 & ", " & _
                                             AmtDue & ", '" & _
                                             Date.Now() & "')", NewCon)

                Rows.ExecuteNonQuery()

            Next

        Catch ex As Exception
            MessageBox.Show("Error Updating Bill PL: " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub


    Private Sub ConfirmBillRecd()

        Dim frm As New JournalList

        frm.JournalTableAdapter.Fill(frm.MyDataSet.Journal)
        Dim MyRow As MainDataSet.JournalRow
        MyRow = frm.MyDataSet.Journal.FindByJournalID(MyReturnedID)
        If MyRow IsNot Nothing Then

            With MyRow

                .BeginEdit()
                .BillRecd = True
                .EndEdit()

            End With

            frm.JournalTableAdapter.Update(frm.MyDataSet)

        End If

    End Sub

    Private Sub AcPostSave(ByVal passedJournalID As Integer, ByVal acPBSID As Integer, ByVal acPPLID As Integer, ByVal acPDescription As String, ByVal acPAccountID As Integer, ByVal acPDrCrID As Integer, ByVal acPAmount As Double, Optional ByVal ActivityID As Integer = 1, Optional ByVal MinistryID As Integer = 0)

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim RecAffected As Integer = 0

        Try

            Dim Rows As New OleDbCommand("INSERT INTO ActPosting (JournalID, Description, JournalBSID, JournalPLID, JournalNo, Dated, TransTypeID, AccountID, DrCrID, Amount, Posted, ClosedFY, NameID, [TableID], TableName, StaffID, Reconciled, ExchangeRate, CurrencyID, Active, ClassID, CompanyID, ActivityID, LastUpdated) VALUES (" & passedJournalID & ", """ & acPDescription & """, " & acPBSID & ", " & acPPLID & ", """ & JournNo & """, '" & JournDate.Date & "', " & _TransType & ", " & acPAccountID & ", " & acPDrCrID & ", " & acPAmount & ", " & _Posting & ", " & _ClosedFY & ", " & JournNameID & ", " & JournTableID & ", '" & JournTableName & "', " & LoginStaffID & ", " & False & ", " & ExRate & ", " & FCurrencyID & ", " & 1 & ", " & valClassID & ", " & MyCompanyID & ", " & ActivityID & ", '" & Date.Now() & "')", NewCon)

            RecAffected = Rows.ExecuteNonQuery()

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

    Private Sub PymtSaveDetails(ByVal JID As Integer, ByVal JDesc As String, ByVal JDate As Date, ByVal JNo As String, ByVal JAmt As Double, ByVal JAmtDue As Double, ByVal JAmtPaid As Double, ByVal JInvBillID As Integer)

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try

            Dim RecAffected As Integer = 0

            Dim Rows As New OleDbCommand("INSERT INTO PaymentDetails (JournalID, InvBillID, Description, Dated, [Number], OriginalAmt, AmtDue, AmtPaid)" & _
                                         " VALUES (" & JID & ", " & JInvBillID & ", """ & _
                                         JDesc & """, '" & _
                                         JDate & "', """ & _
                                         JNo & """, " & _
                                         JAmt & ", " & _
                                         JAmtDue & ", " & _
                                         JAmtPaid & ")", NewCon)

            RecAffected = Rows.ExecuteNonQuery()

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub


    Private Sub ReceiptPreview(ByVal JID As Integer)

        Me.PaymentDetailsTableAdapter.Fill(Me.MyDataSet.PaymentDetails)

        rptMyID = JID

        Select Case _TransType

            Case 3 'Make payment

                If IsAdvance = False Then

                    frmSupplierPayment.Close()
                    Call OpenChildForm(frmSupplierPayment)

                Else

                    'frmSupplierAdvancePymt.Close()
                    'Call OpenChildForm(frmSupplierAdvancePymt)

                End If

            Case 5 'Receive payment


                If IsAdvance = False Then

                    frmCustomerPayment.Close()
                    ''call the form with the report
                    Call OpenChildForm(frmCustomerPayment)

                Else

                    'frmCustomerAdvancePymt.Close()
                    ' ''call the form with the report
                    'Call OpenChildForm(frmCustomerAdvancePymt)

                End If

            Case 22 'Make Refund

                frmCustomerRefund.Close()

                ''call the form with the report
                Call OpenChildForm(frmCustomerRefund)

            Case 14 'Cash Purchase

                rptTitle = "Church Expensse"
                rptJournNo = "Ref No:"
                isMakePurchase = True
                frmCustomerInvoice.Close()

                ''call the form with the report
                frmSupplierItemReceipt.Text = " Direct Church Expense"
                Call OpenChildForm(frmSupplierItemReceipt)



            Case 23 'Receive Refund

                frmSupplierRefund.Close()

                ''call the form with the report
                Call OpenChildForm(frmSupplierRefund)

            Case 8 'Cash Receipt

                rptTitle = "Tithe&Contribution Receipt"
                rptJournNo = "Receipt No:"

                frmCustomerInvoice.Close()

                ''call the form with the report
                frmCustomerInvoice.Text = " Tithe&Contribution Receipt"
                Call OpenChildForm(frmCustomerInvoice)

        End Select

    End Sub


    Private Sub RcvPymtCalculate()

        Dim rowCount As Integer = Me.DialogJournalRecvPymtDataGridView.RowCount
        i = 0
        TotalAmt = 0.0

        OverPayments = 0.0
        TotalAmtPaid = 0.0
        TotalAmtPayable = 0.0

        Try
            Do While i < rowCount
                Dim NewAmtDue As Double = 0
                JRcvPymtPay = 0
                JRcvPymtAmtDue = 0
                JRcvPymtOrigAmt = 0
                JRcvPymtCredits = 0

                If Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, i).Value = True Then

                    JRcvPymtPay = Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, i).Value
                    JRcvPymtAmtDue = Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, i).Value
                    JRcvPymtOrigAmt = Me.DialogJournalRecvPymtDataGridView(RcvPymtTotalAmt, i).Value

                    NewAmtDue = JRcvPymtAmtDue - JRcvPymtPay

                    'Get the Real Values
                    If JRcvPymtPay > JRcvPymtAmtDue Then 'Over-payment
                        OverPayments += JRcvPymtPay - JRcvPymtAmtDue
                        TotalAmtPayable += JRcvPymtAmtDue
                    Else
                        TotalAmtPayable += JRcvPymtPay
                    End If

                    TotalAmtPaid += JRcvPymtPay



                    'If NewAmtDue <= 0 Then
                    '    Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, i).Value = JRcvPymtAmtDue
                    '    Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, i).Value = 0.0

                    'Else
                    '    Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, i).Value = NewAmtDue
                    'End If
                    'JRcvPymtPay = 0.0
                    'JRcvPymtPay = Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, i).Value
                    TotalAmt += JRcvPymtPay
                    'TotalAmt += Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, i).Value

                End If

                i += 1
            Loop
            'Me.TotalAmtTextBox.Text = TotalAmt

        Catch ex As Exception
            MessageBox.Show("Error in Receive Payment Calculate" & ex.Message)
        End Try

    End Sub

    Private Sub BillPymtCalculate()

        Dim NewAmtDue As Double = 0.0

        Dim rowCount As Integer = Me.DialogJournalPayBillDataGridView.RowCount
        i = 0
        TotalAmt = 0.0
        Try

            Do While i < rowCount

                NewAmtDue = 0.0
                JBillPymtPay = 0.0
                JBillPymtAmtDue = 0.0
                JBillPymtOrigAmt = 0.0
                JBillPymtCredits = 0.0

                If Me.DialogJournalPayBillDataGridView(PayBillAppTo, i).Value = True Then

                    JBillPymtPay = Me.DialogJournalPayBillDataGridView(PayBillPayment, i).Value 'Amt Payed
                    JBillPymtAmtDue = Me.DialogJournalPayBillDataGridView(PayBillAmtDue, i).Value 'Amt Due
                    JBillPymtOrigAmt = Me.DialogJournalPayBillDataGridView(PayBillTotalAmt, i).Value 'Total Amt

                    NewAmtDue = JBillPymtAmtDue - JBillPymtPay


                    'Get the Real Values
                    If JBillPymtPay > JBillPymtAmtDue Then 'Over-payment
                        OverPayments += JBillPymtPay - JBillPymtAmtDue
                        TotalAmtPayable += JBillPymtAmtDue
                    Else
                        TotalAmtPayable += JBillPymtPay
                    End If

                    TotalAmtPaid += JBillPymtPay


                    'If NewAmtDue <= 0 Then
                    '    Me.DialogJournalPayBillDataGridView(PayBillPayment, i).Value = JBillPymtAmtDue
                    '    Me.DialogJournalPayBillDataGridView(PayBillAmtDue, i).Value = 0.0
                    'Else
                    '    Me.DialogJournalPayBillDataGridView(PayBillAmtDue, i).Value = NewAmtDue
                    'End If
                    'JBillPymtPay = 0.0
                    'JBillPymtPay = Me.DialogJournalPayBillDataGridView(PayBillPayment, i).Value
                    TotalAmt += JBillPymtPay
                    'TotalAmt += Me.DialogJournalPayBillDataGridView(PayBillPayment, i).Value
                Else
                End If

                i += 1

            Loop

            'Me.TotalAmtTextBox.Text = TotalAmt

        Catch ex As Exception
            MessageBox.Show("Error in Bill Payment Calculate" & ex.Message)
        End Try

    End Sub


    Private Sub AssingPayments()

        FormatMe(Me.TotalAmtTextBox)
        TotalUnUsedCredits = Me.TotalAmtTextBox.Text
        Dim RowCount As Integer = 0

        Dim j As Integer = 0

        Select Case _TransType

            Case 3

                RowCount = Me.DialogJournalRecvPymtDataGridView.RowCount
                Do While j < RowCount
                    Dim CurrAmtDue As Double = 0.0
                    If Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = True Then
                        If TotalUnUsedCredits = 0.0 Then
                            MainMDI.StatusLabel.Text = "No enough credits to apply to this Bill"
                            Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = False
                            Exit Do
                            Exit Select
                            Exit Sub
                        End If
                        CurrAmtDue = Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, j).Value
                        If TotalUnUsedCredits > CurrAmtDue Then
                            Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = CurrAmtDue
                            TotalUnUsedCredits -= CurrAmtDue
                        Else
                            Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = TotalUnUsedCredits
                            TotalUnUsedCredits = 0.0
                        End If
                    End If

                    j += 1
                Loop

            Case 5

                RowCount = Me.DialogJournalRecvPymtDataGridView.RowCount
                Do While j < RowCount
                    Dim CurrAmtDue As Double = 0.0
                    If Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = True Then
                        If TotalUnUsedCredits = 0.0 Then
                            MainMDI.StatusLabel.Text = "No enough credits to apply to this Invoice"
                            Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = False
                            Exit Do
                            Exit Select
                            Exit Sub
                        End If
                        CurrAmtDue = Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, j).Value
                        If TotalUnUsedCredits > CurrAmtDue Then
                            Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = CurrAmtDue
                            TotalUnUsedCredits -= CurrAmtDue
                        Else
                            Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = TotalUnUsedCredits
                            TotalUnUsedCredits = 0.0
                        End If
                    End If

                    j += 1
                Loop

        End Select

    End Sub

    Private Sub MakeRefundCalculate()

        Dim rowCount As Integer = Me.MakeRefundDataGridView.RowCount
        i = 0
        TotalAmt = 0
        Try
            Do While i < rowCount

                Dim NewAmtDue As Double = 0
                JMakeRefPay = 0
                JMakeRefAmtDue = 0
                JMakeRefOrigAmt = 0
                JMakeRefCredits = 0

                If Me.MakeRefundDataGridView(MakeRefAppTo, i).Value = True Then

                    JMakeRefPay = Me.MakeRefundDataGridView(MakeRefPayment, i).Value
                    JMakeRefAmtDue = Me.MakeRefundDataGridView(MakeRefAmtDue, i).Value
                    JMakeRefOrigAmt = Me.MakeRefundDataGridView(MakeRefTotalAmt, i).Value

                    NewAmtDue = JMakeRefAmtDue - JMakeRefPay

                    'If NewAmtDue <= 0 Then
                    '    Me.MakeRefundDataGridView(MakeRefPayment, i).Value = JMakeRefAmtDue
                    '    Me.MakeRefundDataGridView(MakeRefAmtDue, i).Value = 0.0

                    'Else
                    '    Me.MakeRefundDataGridView(MakeRefAmtDue, i).Value = NewAmtDue
                    'End If
                    ''JMakeRefPay = 0.0
                    ''JMakeRefPay = Me.MakeRefundDataGridView(MakeRefPayment, i).Value
                    TotalAmt += JMakeRefPay
                    'TotalAmt += Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, i).Value

                End If

                i += 1
            Loop
            Me.TotalAmtTextBox.Text = TotalAmt

        Catch ex As Exception
            MessageBox.Show("Error in Make Refund Calculate" & ex.Message)
        End Try

    End Sub

    Private Sub RcvRefundCalculate()

        Dim rowCount As Integer = Me.ReceiveRefundDataGridView.RowCount
        i = 0
        TotalAmt = 0.0
        Try
            Do While i < rowCount

                Dim NewAmtDue As Double = 0
                JRcvRefPay = 0.0
                JRcvRefAmtDue = 0.0
                JRcvRefOrigAmt = 0.0
                JRcvRefCredits = 0.0

                If Me.ReceiveRefundDataGridView(RcvRefAppTo, i).Value = True Then

                    JRcvRefPay = Me.ReceiveRefundDataGridView(RcvRefPayment, i).Value
                    JRcvRefAmtDue = Me.ReceiveRefundDataGridView(RcvRefAmtDue, i).Value
                    JRcvRefOrigAmt = Me.ReceiveRefundDataGridView(RcvRefTotalAmt, i).Value

                    NewAmtDue = JRcvRefAmtDue - JRcvRefPay

                    'If NewAmtDue <= 0 Then
                    '    Me.ReceiveRefundDataGridView(RcvRefAmtDue, i).Value = 0.0

                    'Else
                    '    Me.ReceiveRefundDataGridView(RcvRefAmtDue, i).Value = NewAmtDue
                    'End If

                    'JRcvRefPay = 0.0
                    'JRcvRefPay = Me.ReceiveRefundDataGridView(RcvRefPayment, i).Value
                    TotalAmt += JRcvRefPay
                    'TotalAmt += Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, i).Value

                End If

                i += 1
            Loop
            Me.TotalAmtTextBox.Text = TotalAmt

        Catch ex As Exception
            MessageBox.Show("Error in Receive Refund Calculate" & ex.Message)
        End Try

    End Sub


    Private Sub ItemDescription()

        Dim rowCount As Integer

        If _TransType = 11 Or _TransType = 12 Then
            rowCount = Me.DialogJournalBSDataGridView.RowCount
        Else
            rowCount = Me.DialogJournalBSDataGridView.RowCount - 1
        End If


        Dim i As Integer = 0
        Try
            Do While i < rowCount

                'get the selected item id
                If Me.DialogJournalBSDataGridView(BSdItem, i).Value Is DBNull.Value Then

                Else

                    If Me.DialogJournalBSDataGridView(BSdItem, i).Value >= 1 Then

                        Dim ItmID = Me.DialogJournalBSDataGridView(BSdItem, i).Value
                        'Dim BSID = Me.DialogJournalBSDataGridView(BSdJBSID, i).Value

                        If Me.DialogJournalBSDataGridView(BSdQuan, i).Value Is DBNull.Value Then
                            Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0.0
                        ElseIf Me.DialogJournalBSDataGridView(BSdQuan, i).Value Is Nothing Then
                            Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0.0
                        End If
                        'MessageBox.Show("Quan = " & Me.DialogJournalBSDataGridView(BSdQuan, i).Value)
                        Dim ItmQuantity As Double = Me.DialogJournalBSDataGridView(BSdQuan, i).Value

                        Dim ItemRow As MainDataSet.ItemsRow


                        ItemRow = MyDataSet.Items.FindByItemID(ItmID)
                        Dim ItmDesc As String = ItemRow.PurchaseDesc
                        Dim ItmTax As Integer = ItemRow.PurchaseTaxID
                        Dim ItmTyp As Integer = ItemRow.ItemTypeID

                        Dim OnHand As Double = ItemRow.OnHand
                        Dim OnOrder As Double = ItemRow.OnOrder
                        Dim Min As Double = ItemRow.Min
                        Dim Max As Double = ItemRow.Max
                        Dim SP As Double = ItemRow.SalePrice
                        Dim Cost As Double = ItemRow.Cost

                        ''Determine the transaction type
                        'If _TransType = 1 Or _TransType = 8 Or _TransType = 12 Then
                        '    '1=Invoice; 8=Cash sale; 12= Debit Memo

                        '    If ItmTyp = 2 Then 'Stock part item
                        '        Dim NewStock As Double = 0.0
                        '        If OnHand > 0 Then
                        '            If ItmQuantity > OnHand Then
                        '                'MessageBox.Show("Items On-Stock(" & OnHand & ") is less than the quantity required")
                        '                System.Console.Beep()
                        '                MDIAccounts.MainStatusLabel.ForeColor = Color.Red
                        '                MDIAccounts.MainStatusLabel.Text = "Items On-Stock(" & OnHand & ") is less than the quantity required"
                        '                Me.DialogJournalBSDataGridView(BSdQuan, i).Value = OnHand

                        '            End If

                        '            NewStock = OnHand - ItmQuantity
                        '            If NewStock <= Min Then
                        '                'MessageBox.Show("Your Stock is getting low")
                        '                MDIAccounts.MainStatusLabel.Text = "Your Stock is getting low...!!"
                        '                System.Console.Beep()
                        '                MDIAccounts.MainStatusLabel.ForeColor = Color.Red

                        '            End If
                        '        Else
                        '            'MessageBox.Show("You are out-of Stock")
                        '            Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0.0
                        '            System.Console.Beep()
                        '            MDIAccounts.MainStatusLabel.ForeColor = Color.Red
                        '            MDIAccounts.MainStatusLabel.Text = "You are out-of Stock...!!"

                        '        End If

                        '    ElseIf _TransType = 4 Or _TransType = 11 Then
                        '        '4=Bill; 11=Credit Memo

                        '        If ItmTyp = 2 Then 'Stock part item
                        '            Dim NewStock As Double = ItmQuantity + OnHand
                        '            If NewStock > Max Then
                        '                'MessageBox.Show("Items New Stock(" & NewStock & ") exceeds Maximum Stock(" & Max & ")")
                        '                MDIAccounts.MainStatusLabel.Text = "Items New Stock(" & NewStock & ") exceeds Maximum Stock(" & Max & ")"
                        '                Me.DialogJournalBSDataGridView(BSdQuan, i).Value = Max - OnHand

                        '            End If
                        '        End If

                        '    ElseIf _TransType = 2 Then

                        '    End If

                        'End If

                        Me.DialogJournalBSDataGridView(BSdDesc, i).Value = ItmDesc

                        'If Me.DialogJournalBSDataGridView(BSdTax, i).Value <> ItmTax Then

                        'Else
                        '    Me.DialogJournalBSDataGridView(BSdTax, i).Value = ItmTax

                        'End If

                        'Me.DialogJournalBSDataGridView(BSdTax, i).Value = ItmTax

                        'If _TransType = 1 Or _TransType = 7 Or _TransType = 8 Or _TransType = 11 Or _TransType = 20 Then
                        '    '1=Invoice; 7=Sales Order; 8=Cash Sale; 11= Credit Memo; 20=Estimate
                        '    Me.DialogJournalBSDataGridView(BSdRate, i).Value = SP
                        'ElseIf _TransType = 2 Or _TransType = 4 Or _TransType = 6 Or _TransType = 12 Or _TransType = 14 Then
                        '    '2=PO; 4=Bill; 6=Item Receipt; 12= Debit Memo; 14=Cash purchase
                        '    Me.DialogJournalBSDataGridView(BSdRate, i).Value = Cost
                        'End If

                    End If

                End If
                i += 1
            Loop

        Catch ex As Exception
            MessageBox.Show("Problem " & ex.ToString(), "Problem")
        End Try

    End Sub

    Private Sub ItemEditDescription()

        Dim rowCount As Integer
        If _TransType = 11 Or _TransType = 12 Then
            rowCount = Me.DialogJournalBSDataGridView.RowCount
        Else
            rowCount = Me.DialogJournalBSDataGridView.RowCount - 1
        End If

        Dim i As Integer = 0

        Try
            Do While i < rowCount

                'get the selected item id
                If Me.DialogJournalBSDataGridView(BSdItem, i).Value Is DBNull.Value Then
                    ' MessageBox.Show("Unknown")
                Else

                    If Me.DialogJournalBSDataGridView(BSdItem, i).Value >= 1 Then
                        Dim ItmID = Me.DialogJournalBSDataGridView(BSdItem, i).Value
                        Dim BSID = Me.DialogJournalBSDataGridView(BSdJBSID, i).Value

                        If Me.DialogJournalBSDataGridView(BSdQuan, i).Value Is DBNull.Value Or Me.DialogJournalBSDataGridView(BSdQuan, i).Value Is Nothing Then
                            Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0.0
                        End If
                        'MessageBox.Show("Quan = " & Me.DialogJournalBSDataGridView(BSdQuan, i).Value)
                        Dim ItmQuantity As Double = Me.DialogJournalBSDataGridView(BSdQuan, i).Value

                        Dim ItemRow As MainDataSet.ItemsRow

                        Dim OldQuan As Double

                        If con.State = ConnectionState.Closed Then
                            con.Open() 'Open connection
                        End If

                        Dim dr As OleDbDataReader

                        Dim checkJBS As New OleDbCommand("SELECT * FROM JournalBS WHERE " & _
                                             "JournalBSID = " & BSID, con)
                        dr = checkJBS.ExecuteReader()

                        Do While dr.Read()
                            OldQuan = dr("Quan")
                        Loop
                        dr.Close() 'close the dr
                        con.Close() 'Close connection
                        ' MessageBox.Show("OLD QUANTITY = " & OldQuan)


                        ItemRow = MyDataSet.Items.FindByItemID(ItmID)
                        Dim ItmDesc As String = ItemRow.PurchaseDesc
                        Dim ItmTax As Integer = ItemRow.PurchaseTaxID
                        Dim ItmTyp As Integer = ItemRow.ItemTypeID

                        Dim OnHand As Double = ItemRow.OnHand
                        Dim OnOrder As Double = ItemRow.OnOrder
                        Dim Min As Double = ItemRow.Min
                        Dim Max As Double = ItemRow.Max
                        Dim SP As Double = ItemRow.SalePrice
                        Dim Cost As Double = ItemRow.Cost

                        ''Determine the transaction type
                        'If _TransType = 1 Or _TransType = 8 Or _TransType = 12 Then

                        '    If ItmTyp = 2 Then 'Stock part item
                        '        Dim NewStock As Double = 0.0
                        '        Dim OldStock As Double = 0.0
                        '        OldStock = OnHand + OldQuan
                        '        If OnHand > 0 Then
                        '            If ItmQuantity > OldStock Then
                        '                'MessageBox.Show("Items On-Stock(" & OnHand & ") is less than the quantity required")
                        '                System.Console.Beep()
                        '                MDIAccounts.MainStatusLabel.ForeColor = Color.Red
                        '                MDIAccounts.MainStatusLabel.Text = "Items On-Stock(" & OldStock & ") is less than the quantity required"
                        '                Me.DialogJournalBSDataGridView(BSdQuan, i).Value = OldStock
                        '            End If
                        '            NewStock = OnHand - ItmQuantity
                        '            If NewStock <= Min Then
                        '                'MessageBox.Show("Your Stock is getting low")
                        '                MDIAccounts.MainStatusLabel.Text = "Your Stock is getting low...!!"
                        '                System.Console.Beep()
                        '                MDIAccounts.MainStatusLabel.ForeColor = Color.Red
                        '            End If
                        '        Else
                        '            'MessageBox.Show("You are out-of Stock")
                        '            MDIAccounts.MainStatusLabel.Text = "You are out-of Stock...!!"
                        '            System.Console.Beep()
                        '            MDIAccounts.MainStatusLabel.ForeColor = Color.Red
                        '            Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0.0
                        '        End If

                        '    ElseIf _TransType = 4 Or _TransType = 11 Then

                        '        If ItmTyp = 2 Then 'Stock part item
                        '            Dim OldStock As Double = 0.0
                        '            OldStock = OnHand + OldQuan
                        '            Dim NewStock As Double = ItmQuantity + OldStock
                        '            If NewStock > Max Then
                        '                'MessageBox.Show("Items New Stock(" & NewStock & ") exceeds Maximum Stock(" & Max & ")")
                        '                MDIAccounts.MainStatusLabel.Text = "Items New Stock(" & NewStock & ") exceeds Maximum Stock(" & Max & ")"
                        '                Me.DialogJournalBSDataGridView(BSdQuan, i).Value = Max - OldStock

                        '            End If
                        '        End If

                        '    ElseIf _TransType = 2 Then

                        '    End If

                        'End If

                        Me.DialogJournalBSDataGridView(BSdDesc, i).Value = ItmDesc
                        'Me.DialogJournalBSDataGridView(BSdTax, i).Value = ItmTax

                        'If _TransType = 1 Or _TransType = 7 Or _TransType = 8 Or _TransType = 11 Or _TransType = 20 Then
                        '    '1=Invoice; 7=Sales Order; 8=Cash Sale; 11= Credit Memo; 20=Estimate
                        '    Me.DialogJournalBSDataGridView(BSdRate, i).Value = SP
                        'ElseIf _TransType = 2 Or _TransType = 4 Or _TransType = 6 Or _TransType = 12 Or _TransType = 14 Then
                        '    '2=PO; 4=Bill; 6=Item Receipt; 12= Debit Memo; 14=Cash purchase
                        '    Me.DialogJournalBSDataGridView(BSdRate, i).Value = Cost
                        'End If

                    End If
                End If
                i += 1
            Loop

        Catch ex As Exception
            MessageBox.Show("Problem " & ex.ToString(), "Problem")
        End Try

    End Sub

    Private Sub StockCheck()

        Dim rowCount As Integer

        If _TransType = 11 Or _TransType = 12 Then
            rowCount = Me.DialogJournalBSDataGridView.RowCount
        Else
            rowCount = Me.DialogJournalBSDataGridView.RowCount - 1
        End If


        Dim i As Integer = 0
        Try
            Do While i < rowCount
                Dim ItemType As Integer = 0

                'get the selected item id
                If Not Me.DialogJournalBSDataGridView(BSdItem, i).Value Is DBNull.Value Then

                    If Me.DialogJournalBSDataGridView(BSdItem, i).Value >= 1 Then

                        Dim ItmID = Me.DialogJournalBSDataGridView(BSdItem, i).Value
                        If Me.DialogJournalBSDataGridView(BSdQuan, i).Value Is DBNull.Value Then
                            Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0.0
                        ElseIf Me.DialogJournalBSDataGridView(BSdQuan, i).Value Is Nothing Then
                            Me.DialogJournalBSDataGridView(BSdQuan, i).Value = 0.0
                        End If
                        Dim ItmQuantity As Double = Me.DialogJournalBSDataGridView(BSdQuan, i).Value

                        'Get the item Valuation Method
                        If con.State = ConnectionState.Closed Then con.Open()
                        Dim dr As OleDbDataReader
                        Dim rows As New OleDbCommand

                        Dim Str As String = "SELECT ItemTypeID, ValuationID FROM Items WHERE ItemID = " & ItmID
                        rows.CommandText = Str
                        rows.Connection = con
                        dr = rows.ExecuteReader()
                        Dim myValuation As Integer = 0
                        Do While dr.Read()
                            If Not dr("ItemTypeID") Is DBNull.Value Then ItemType = dr("ItemTypeID")
                            If Not dr("ValuationID") Is DBNull.Value Then myValuation = dr("ValuationID")
                            Exit Do
                        Loop
                        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                        '1:Ivoice; 8:Cash Sales; 12:Dr Memo


                        'cHECK THE STOCK WHEN PAYING OUT

                        If Not Me.InKindCheckBox.Checked Then

                            If _TransType = 1 Or _TransType = 8 Or _TransType = 12 Then

                                If con.State = ConnectionState.Closed Then con.Open()
                                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                                Str = "SELECT StockBal FROM Stock WHERE ItemID = " & ItmID & " And StockBal > 0 And TransTypeID IN (2, 14, 16)"
                                rows.CommandText = Str
                                rows.Connection = con
                                dr = rows.ExecuteReader()
                                Dim StkBal As Double = 0
                                Do While dr.Read()
                                    If Not dr("StockBal") Is DBNull.Value Then StkBal += dr("StockBal")
                                Loop
                                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                                If ItmQuantity > StkBal And ItemType = 2 Then 'Access stock
                                    MainMDI.StatusLabel.Text = "Items On-Stock(" & StkBal & ") is less than the quantity required"
                                    Me.DialogJournalBSDataGridView(BSdQuan, i).Value = StkBal
                                End If

                            ElseIf _TransType = 11 Then 'Credit Memo

                                Dim StkQuan As Double = 0
                                Dim rtJID As Integer = 0
                                If _journalID = 0 Then
                                    rtJID = GetCurrentJournalID()
                                Else
                                    If Me.JournalIDTextBox.Text <> "" Then
                                        rtJID = Me.JournalIDTextBox.Text
                                        'TODO:Check the sum of all invoices affected by this CrMemo

                                    End If
                                End If

                                If con.State = ConnectionState.Closed Then con.Open()
                                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                                Str = "SELECT Quantity FROM Stock WHERE ItemID = " & ItmID & " And JournalID = " & rtJID
                                rows.CommandText = Str
                                rows.Connection = con
                                dr = rows.ExecuteReader()
                                Do While dr.Read()
                                    If Not dr("Quantity") Is DBNull.Value Then StkQuan += dr("Quantity")
                                Loop
                                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()


                            End If

                        Else
                            If _TransType = 3 Then

                                If con.State = ConnectionState.Closed Then con.Open()
                                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                                Str = "SELECT StockBal FROM Stock WHERE ItemID = " & ItmID & " And StockBal > 0 And TransTypeID IN (2, 14, 16)"
                                rows.CommandText = Str
                                rows.Connection = con
                                dr = rows.ExecuteReader()
                                Dim StkBal As Double = 0
                                Do While dr.Read()
                                    If Not dr("StockBal") Is DBNull.Value Then StkBal += dr("StockBal")
                                Loop
                                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                                If ItmQuantity > StkBal And ItemType = 2 Then 'Access stock
                                    MainMDI.StatusLabel.Text = "Items On-Stock(" & StkBal & ") is less than the quantity required"
                                    Me.DialogJournalBSDataGridView(BSdQuan, i).Value = StkBal
                                End If

                            ElseIf _TransType = 11 Then 'Credit Memo

                                Dim StkQuan As Double = 0
                                Dim rtJID As Integer = 0
                                If _journalID = 0 Then
                                    rtJID = GetCurrentJournalID()
                                Else
                                    If Me.JournalIDTextBox.Text <> "" Then
                                        rtJID = Me.JournalIDTextBox.Text
                                        'TODO:Check the sum of all invoices affected by this CrMemo

                                    End If
                                End If

                                If con.State = ConnectionState.Closed Then con.Open()
                                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                                Str = "SELECT Quantity FROM Stock WHERE ItemID = " & ItmID & " And JournalID = " & rtJID
                                rows.CommandText = Str
                                rows.Connection = con
                                dr = rows.ExecuteReader()
                                Do While dr.Read()
                                    If Not dr("Quantity") Is DBNull.Value Then StkQuan += dr("Quantity")
                                Loop
                                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()


                            End If


                        End If


                    End If

                End If
                i += 1
            Loop

        Catch ex As Exception
            MessageBox.Show("Problem Occurred" & ex.ToString(), "Error")
        End Try

    End Sub

    Private Sub AccountDescription()

        Try

            'get the selected taxcode
            If Not Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLdAct).Value Is DBNull.Value Then

                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLdAct).Value >= 1 Then
                    Dim ActID = Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLdAct).Value

                    Dim ActDesc As String = ""

                    If con.State = ConnectionState.Closed Then con.Open()
                    Dim dr As OleDbDataReader
                    Dim rows As New OleDbCommand
                    Dim str As String = "SELECT Description FROM Accounts WHERE AccountID = " & ActID
                    rows.CommandText = str
                    rows.Connection = con
                    dr = rows.ExecuteReader()
                    Do While dr.Read()
                        If Not dr("Description") Is DBNull.Value Then ActDesc += dr("Description")
                    Loop
                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                    'Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLdDesc).Value = ActDesc

                End If

            End If

        Catch ex As Exception
            MessageBox.Show("Problem " & ex.ToString(), "Problem")
        End Try
        If con.State = ConnectionState.Open Then con.Close()

    End Sub

#End Region

#Region "Journal DataGrid Operations"

    Private Sub DialogJournalPLDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalPLDataGridView.CellContentClick

    End Sub

    Private Sub DialogJournalPLDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles DialogJournalPLDataGridView.CellBeginEdit

        If _TransType <> 12 Then

            Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLdJID).Value = _journalID
            Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLdDrCr).Value = _JDCrDrID
            Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLdLUpdated).Value = Date.Now()
            MainMDI.StatusLabel.ForeColor = Color.Black

            If Me.DialogJournalPLDataGridView.CurrentRow.Cells(Me.DialogJournalPLDataGridJournalPLID.DisplayIndex).Value Is DBNull.Value Then
                Me.DialogJournalPLDataGridView.CurrentRow.Cells(Me.DialogJournalPLDataGridJournalPLID.DisplayIndex).Value = 0
            End If
            If Me.DialogJournalPLDataGridView.CurrentRow.Cells(Me.DialogJournalPLDataGridJournalPLID.DisplayIndex).Value Is Nothing Then
                Me.DialogJournalPLDataGridView.CurrentRow.Cells(Me.DialogJournalPLDataGridJournalPLID.DisplayIndex).Value = 0
            End If

            If Me.DialogJournalPLDataGridView.CurrentRow.IsNewRow Then
                Me.DialogJournalPLDataGridView.CurrentRow.Cells(Me.JournalPLdgridActivityID.DisplayIndex).Value = 1
            End If

        End If

    End Sub

    Private Sub DialogJournalPLDataGridView_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DialogJournalPLDataGridView.KeyUp

    End Sub

    Private Sub DialogJournalPLDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalPLDataGridView.CellEnter

    End Sub

    Private Sub DialogJournalPLDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalPLDataGridView.CellLeave

        If FrmShown = True Then

            If Me.DialogJournalPLDataGridView.IsCurrentCellInEditMode = True Then

                If DialogJournalPLDataGridView.IsCurrentCellDirty Then
                    DialogJournalPLDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                End If

                Dim ActvIDIndex As Integer = Me.JournalPLdgridActivityID.DisplayIndex

                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(ActvIDIndex).Value Is DBNull.Value Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(ActvIDIndex).Value = 1
                End If

                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(ActvIDIndex).Value Is Nothing Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(ActvIDIndex).Value = 1
                End If

                If Not Me.InKindCheckBox.Checked Then
                    If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
                                    And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then

                        'Call procedures
                        Call ExpCalculate()
                        Call ItemCalculate()
                        Call BSTotal()
                        Call PLTotal()

                        Call AccountDescription()

                        TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                        Me.TotalAmtTextBox.Text = TotalAmt

                        TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                        Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                        Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                        Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                        FormatMe(Me.TotalAmtTextBox)
                        Call FormatItemsTab(ItmsTab)
                        Call FormatExpTab(ExpTab)

                       

                    End If


                    else
                    'Call procedures
                    Call ExpCalculate()
                    Call ItemCalculate()
                    Call BSTotal()
                    Call PLTotal()

                    Call AccountDescription()

                    TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                    Me.TotalAmtTextBox.Text = TotalAmt

                    TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                    Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                    Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                    Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                    FormatMe(Me.TotalAmtTextBox)
                    Call FormatItemsTab(ItmsTab)
                    Call FormatExpTab(ExpTab)
                End If


                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Status"

            End If

        End If

    End Sub

    Private Sub DialogJournalPLDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DialogJournalPLDataGridView.DataError

        'System.Console.Beep()
        'Me.MainStatusLabel.ForeColor = Color.Red
        'Me.MainStatusLabel.Text = "Invalid data entry in PL...!!"

    End Sub

    Private Sub FormatItemsTab(ByVal TxtVal As Decimal)

        Try

            Dim fig As Decimal = TxtVal 'check if it is multiple zeros, <> 0
            If fig = 0 Then
                TxtVal = "0.00"
                If Me.InKindCheckBox.Checked Then Me.InKindItemsTab.Text = "Items   Kshs " & TxtVal

            Else 'the textbox has a value which needs to be rounded off to nearest 5 cents
                Dim myMod As Decimal = TxtVal Mod 0.05D

                If myMod >= 0 AndAlso myMod < 0.025 Then
                    fig = System.Math.Round((fig - myMod), 2, MidpointRounding.AwayFromZero)
                ElseIf myMod >= 0.025 Then
                    fig = System.Math.Round((fig - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
                End If

                TxtVal = fig.ToString("###,###.00") 'finally format the result

                If Me.InKindCheckBox.Checked Then

                    If _TransType = 13 Then
                        Me.InKindItemsTab.Text = "ContributionType"
                    Else
                        Me.InKindItemsTab.Text = "ContributionType   Kshs " & TxtVal
                    End If

                Else

                    If _TransType = 13 Then
                        Me.DialogJournalItemsTabPage.Text = "ContributionType"
                    Else
                        Me.DialogJournalItemsTabPage.Text = "ContributionType   Kshs " & TxtVal
                    End If

                End If

            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Format Error!")
            'Finally
            'Return Box.Text 'send the result back to the requesting textbox
        End Try

    End Sub

    Private Sub FormatExpTab(ByVal TxtVal As Decimal)

        Try

            Dim fig As Decimal = TxtVal 'check if it is multiple zeros, <> 0
            If fig = 0 Then
                TxtVal = "0.00"
                If Me.InKindCheckBox.Checked Then Me.InKindServicesTab.Text = "Expenses   Kshs " & TxtVal
            Else 'the textbox has a value which needs to be rounded off to nearest 5 cents
                Dim myMod As Decimal = TxtVal Mod 0.05D

                If myMod >= 0 AndAlso myMod < 0.025 Then
                    fig = System.Math.Round((fig - myMod), 2, MidpointRounding.AwayFromZero)
                ElseIf myMod >= 0.025 Then
                    fig = System.Math.Round((fig - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
                End If

                TxtVal = fig.ToString("###,###.00") 'finally format the result

                If Me.InKindCheckBox.Checked Then
                    Me.InKindServicesTab.Text = "Expenses   Kshs " & TxtVal

                Else
                    Me.DialogJournalExpensesTabPage.Text = "Expenses   Kshs " & TxtVal

                End If

            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Format Error!")
            'Finally
            'Return Box.Text 'send the result back to the requesting textbox
        End Try

    End Sub


  '' Journal BS Data Grid
    Private Sub DialogJournalBSDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalBSDataGridView.CellContentClick

    End Sub

    Sub DialogJournalBSDataGridView_CurrentCellDirtyStateChanged( _
ByVal sender As Object, ByVal e As EventArgs) _
Handles DialogJournalBSDataGridView.CurrentCellDirtyStateChanged

        If FrmShown = True Then

            'If DialogJournalBSDataGridView.IsCurrentCellDirty Then
            '    DialogJournalBSDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
            'End If

            'If Me.DialogJournalBSDataGridView.IsCurrentCellInEditMode = True Then

            '    Dim ItmIDIndex As Integer = Me.DialogJournalBSDataGridItemID.DisplayIndex
            '    Dim RateIndex As Integer = Me.DialogJournalBSDataGridRate.DisplayIndex
            '    Dim DescIndex As Integer = Me.DialogJournalBSDataGridDescription.DisplayIndex

            '    'Get the Item Price
            '    If Me.DialogJournalBSDataGridView.CurrentCell.ColumnIndex = ItmIDIndex Then

            '        Dim MyID As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmIDIndex).Value
            '        If con.State = ConnectionState.Closed Then con.Open()
            '        Dim dr As OleDbDataReader
            '        Dim rows As New OleDbCommand
            '        Dim myStr As String = "SELECT * FROM Items WHERE ItemID = " & myID
            '        rows.CommandText = myStr
            '        rows.Connection = con
            '        dr = rows.ExecuteReader()
            '        Dim ItmTypID As Integer = 0
            '        Dim Cost As Double = 0.0
            '        Dim SalePrice As Double = 0.0
            '        Dim PurchaseDesc As String = ""
            '        Dim SaleDesc As String = ""

            '        Do While dr.Read()
            '            If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
            '            If Not dr("Cost") Is DBNull.Value Then Cost = dr("Cost")
            '            If Not dr("SalePrice") Is DBNull.Value Then SalePrice = dr("SalePrice")
            '            If Not dr("SalesDesc") Is DBNull.Value Then SaleDesc = dr("SalesDesc")
            '            If Not dr("PurchaseDesc") Is DBNull.Value Then PurchaseDesc = dr("PurchaseDesc")
            '            Exit Do
            '        Loop
            '        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            '        If con.State = ConnectionState.Open Then con.Close()

            '        Select Case ItmTypID

            '        End Select

            '        If _TableID = 1 Then 'Customer
            '            Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = SalePrice                       
            '            If ItmTypID <> 6 Then Me.DialogJournalBSDataGridView.CurrentRow.Cells(DescIndex).Value = SaleDesc
            '        Else
            '            Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = Cost
            '            Me.DialogJournalBSDataGridView.CurrentRow.Cells(DescIndex).Value = PurchaseDesc
            '        End If

            '    End If



            '    If BSVisible = 1 Then

            '        If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
            '    And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then
            '            'Call procedures
            '            If _journalID = 0 Then
            '                ' Call ItemDescription()
            '            Else
            '                'Call ItemEditDescription()
            '            End If

            '            'call Procedure to check the sock
            '            Call StockCheck()

            '            Call ExpCalculate()
            '            Call ItemCalculate()
            '            Call BSTotal()
            '            Call PLTotal()

            '            TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
            '            Me.TotalAmtTextBox.Text = TotalAmt

            '            TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
            '            Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

            '            Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
            '            Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

            '            FormatMe(Me.TotalAmtTextBox)
            '            Call FormatItemsTab(ItmsTab)
            '            Call FormatExpTab(ExpTab)

            '        End If

            '    End If

            'End If

            'Call GroupItems()

        End If

    End Sub

    Private Sub DialogJournalBSDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalBSDataGridView.CellClick

        Call GroupItems()

    End Sub

    Private Sub DialogJournalBSDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles DialogJournalBSDataGridView.CellBeginEdit

        If _TransType <> 11 And _TransType <> 12 Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSdJID).Value = _journalID
        End If
        Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSdDrCr).Value = _JDCrDrID
        Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSdLUpdated).Value = Date.Now()

        Dim BSIDIndex As Integer = Me.DialogJournalBSDataGridJournalBSID.DisplayIndex

        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value Is DBNull.Value Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value = 0
        End If
        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value Is Nothing Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value = 0
        End If

        If Me.DialogJournalBSDataGridView.CurrentRow.IsNewRow Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.JournalBSdgridActivityID.DisplayIndex).Value = 1
        End If

    End Sub

    Private Sub DialogJournalBSDataGridView_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DialogJournalBSDataGridView.KeyUp

    End Sub

    Private Sub DialogJournalBSDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalBSDataGridView.CellLeave


        Try

            If FrmShown = True Then

                If Me.DialogJournalBSDataGridView.IsCurrentCellInEditMode = True Then

                    If DialogJournalBSDataGridView.IsCurrentCellDirty Then
                        DialogJournalBSDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                    End If

                    MainMDI.StatusLabel.ForeColor = Color.Black
                    MainMDI.StatusLabel.Text = "Ready"

                    Dim ItmCodeIndex As Integer = Me.JournalBSDataGridItemCode.DisplayIndex
                    Dim ItmQuanIndex As Integer = Me.DialogJournalBSDataGridQuan.DisplayIndex
                    Dim ItmIDIndex As Integer = Me.DialogJournalBSDataGridItemID.DisplayIndex
                    Dim ActvIDIndex As Integer = Me.JournalBSdgridActivityID.DisplayIndex

                    If Me.DialogJournalBSDataGridView.CurrentCell.ColumnIndex = ItmCodeIndex Then
                        Call SearchItemCode(, True)
                    ElseIf Me.DialogJournalBSDataGridView.CurrentCell.ColumnIndex = ItmIDIndex Then
                        Call SearchItemCode(True)
                    End If

                    Dim RateIndex As Integer = Me.DialogJournalBSDataGridRate.DisplayIndex
                    Dim DescIndex As Integer = Me.DialogJournalBSDataGridDescription.DisplayIndex

                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActvIDIndex).Value Is DBNull.Value Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActvIDIndex).Value = 1
                    End If

                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActvIDIndex).Value Is Nothing Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActvIDIndex).Value = 1
                    End If

                    'Get the Item Price
                    If Me.DialogJournalBSDataGridView.CurrentCell.ColumnIndex = ItmIDIndex Or Me.DialogJournalBSDataGridView.CurrentCell.ColumnIndex = ItmCodeIndex Then

                        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value Is DBNull.Value Then
                            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 1
                        End If

                        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value Is Nothing Then
                            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 1
                        End If

                        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 0 Then
                            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 1
                        End If

                        Dim MyID As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmIDIndex).Value

                        Dim NewCon As New OleDbConnection(GetConString)
                        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                        Dim dr As OleDbDataReader
                        Dim rows As New OleDbCommand
                        Dim myStr As String = "SELECT * FROM Items WHERE ItemID = " & MyID
                        rows.CommandText = myStr
                        rows.Connection = NewCon
                        dr = rows.ExecuteReader()
                        Dim ItmTypID As Integer = 0
                        Dim Cost As Double = 0.0
                        Dim SalePrice As Double = 0.0
                        Dim PurchaseDesc As String = ""
                        Dim SaleDesc As String = ""

                        Do While dr.Read()
                            If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
                            If Not dr("Cost") Is DBNull.Value Then Cost = dr("Cost")
                            If Not dr("SalePrice") Is DBNull.Value Then SalePrice = dr("SalePrice")
                            If Not dr("SalesDesc") Is DBNull.Value Then SaleDesc = dr("SalesDesc")
                            If Not dr("PurchaseDesc") Is DBNull.Value Then PurchaseDesc = dr("PurchaseDesc")
                            Exit Do
                        Loop

                        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                        If NewCon.State = ConnectionState.Open Then NewCon.Close()

                        Select Case ItmTypID

                        End Select
                        Dim myAccID As Integer = GetCurrentAccountID()
                        If _TableID = 1 Then
                            'Customer
                            'Added for the code/inkind goods tha take any sides
                            If myAccID = 54 Or myAccID = 53 Then
                                If ItmTypID = 2 Then SalePrice = Cost Else SalePrice = SalePrice
                                ' SalePrice = Cost
                            Else
                                SalePrice = SalePrice
                            End If

                            Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = SalePrice
                            If ItmTypID <> 6 Then Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.DialogJournalBSDataGridDescription.DisplayIndex).Value = SaleDesc
                        Else

                            If Me.InKindCheckBox.Checked Then Cost = SalePrice
                            Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = Cost
                            Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.DialogJournalBSDataGridDescription.DisplayIndex).Value = PurchaseDesc
                        End If

                    End If

                    'ADD THE CODE TO CHECK IF THE INKIND IS CHECKED

                    If Me.InKindCheckBox.Checked Then

                        If _TransType = 5 Or _TransType = 3 Or _TransType = 8 Then BSVisible = 1

                        If _journalID = 0 Then
                            ' Call ItemDescription()
                        Else
                            ' Call ItemEditDescription()
                        End If

                        'call Procedure to check the sock
                        Call StockCheck()

                        Call ExpCalculate()
                        Call ItemCalculate()
                        Call BSTotal()
                        Call PLTotal()

                        TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                        Me.TotalAmtTextBox.Text = TotalAmt

                        TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                        Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                        Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                        Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                        FormatMe(Me.TotalAmtTextBox)
                        Call FormatItemsTab(ItmsTab)
                        Call FormatExpTab(ExpTab)

                        MainMDI.StatusLabel.ForeColor = Color.Black
                        MainMDI.StatusLabel.Text = "Ready"
                    End If



                    If BSVisible = 1 Then

                        If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
                    And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then
                            'Call procedures
                            If _journalID = 0 Then
                                ' Call ItemDescription()
                            Else
                                ' Call ItemEditDescription()
                            End If

                            'call Procedure to check the sock
                            Call StockCheck()

                            Call ExpCalculate()
                            Call ItemCalculate()
                            Call BSTotal()
                            Call PLTotal()

                            TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                            Me.TotalAmtTextBox.Text = TotalAmt

                            TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                            Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                            Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                            Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                            FormatMe(Me.TotalAmtTextBox)
                            Call FormatItemsTab(ItmsTab)
                            Call FormatExpTab(ExpTab)

                            MainMDI.StatusLabel.ForeColor = Color.Black
                            MainMDI.StatusLabel.Text = "Ready"

                        End If

                    End If

                End If

                Call GroupItems()

            End If

        Catch ex As Exception

        End Try

    End Sub

    Private Sub SearchItemCode(Optional ByVal isItemID As Boolean = False, Optional ByVal isItemCode As Boolean = False)

        Try

            Dim itmID = Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.DialogJournalBSDataGridItemID.DisplayIndex).Value
            Dim itmCode As String = Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.JournalBSDataGridItemCode.DisplayIndex).Value

            Dim count As Integer = 0

            Dim dr As OleDbDataReader
            If con.State = ConnectionState.Closed Then con.Open() 'Open connection
            Dim selItems As New OleDbCommand("SELECT ItemID, ItemCode FROM Items", con)
            dr = selItems.ExecuteReader()
            'check if there is an existing record

            Do While dr.Read()

                If itmCode Is Nothing Then itmCode = ""
                If itmCode.Length > 0 And isItemCode = True Then
                    If dr("ItemCode") IsNot DBNull.Value Then
                        If dr("ItemCode") = itmCode Then
                            itmID = dr("ItemID")
                            Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.DialogJournalBSDataGridItemID.DisplayIndex).Value = itmID
                            count += 1
                            Exit Do
                        End If
                    End If
                    If count = 0 Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.DialogJournalBSDataGridItemID.DisplayIndex).Value = 0
                    End If
                End If

                If isItemID = True And itmID.ToString().Length > 0 Then
                    If dr("ItemID") = itmID Then
                        If dr("ItemCode") IsNot DBNull.Value Then
                            Dim myCode As String = dr("ItemCode")
                            Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.JournalBSDataGridItemCode.DisplayIndex).Value = myCode
                            count += 1
                        End If
                        Exit Do
                    End If
                    If count = 0 Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.JournalBSDataGridItemCode.DisplayIndex).Value = ""
                    End If
                End If
            Loop
            'close the dr
            dr.Close()
            con.Close() 'close connection

        Catch ex As Exception
            MessageBox.Show("Problem " & ex.ToString(), "Problem")
        End Try

    End Sub

    Private Sub DialogJournalBSDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalBSDataGridView.CellEnter
        If e.ColumnIndex = DialogJournalBSDataGridItemID.DisplayIndex Then
            ' When entering the ItemID column cell
            Dim cell As DataGridViewComboBoxCell = CType(DialogJournalBSDataGridView.Rows(e.RowIndex).Cells(e.ColumnIndex), DataGridViewComboBoxCell)

            ' Enable AutoComplete on the cell
            cell.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
            cell.FlatStyle = System.Windows.Forms.FlatStyle.Flat

            ' This will make it searchable by default in most cases
        End If

    End Sub

    Private Sub DialogJournalBSDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DialogJournalBSDataGridView.DataError

        'System.Console.Beep()
        'Me.MainStatusLabel.ForeColor = Color.Red
        'Me.MainStatusLabel.Text = "Invalid data entry in BS...!!"

    End Sub

    Private Sub DialogJournalBSDataGridView_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogJournalBSDataGridView.VisibleChanged

        If DialogJournalBSDataGridView.Visible = True Then
            ' MessageBox.Show("Eeh...!!! True")
            BSVisible = 1
        Else
            ' MessageBox.Show("Mhh...!!! False")
            BSVisible = 0
        End If

    End Sub

    Private Sub GroupItems()

        Try

            If Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSdItem).Value Is Nothing Or Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSdItem).Value Is DBNull.Value Then
                Me.ViewGroupItemsToolStripMenuItem.Visible = False
                Exit Sub
            End If
            Dim myID As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSdItem).Value
            Dim myRow As MainDataSet.ItemsRow
            Dim MyArray As Array = Me.MyDataSet.Items.Select("ItemID =" & myID)
            If MyArray.Length > 0 Then
                For Each myRow In MyArray
                    If myRow.ItemTypeID = 7 Then 'Group item
                        Me.ViewGroupItemsToolStripMenuItem.Visible = True
                    End If
                Next
            Else
                Me.ViewGroupItemsToolStripMenuItem.Visible = False
                Exit Sub
            End If

        Catch ex As Exception

        End Try

    End Sub

    Private Sub DialogJournalRecvPymtDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles DialogJournalRecvPymtDataGridView.CellBeginEdit

    End Sub


   '' Receive Payment Data Grid
    Private Sub DialogJournalRecvPymtDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalRecvPymtDataGridView.CellContentClick

    End Sub

    Private Sub DialogJournalRecvPymtDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalRecvPymtDataGridView.CellClick

    End Sub

    Private Sub DialogJournalRecvPymtDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalRecvPymtDataGridView.CellLeave

        If FrmShown = True Then

            If Me.DialogJournalRecvPymtDataGridView.IsCurrentCellInEditMode = True Then
                If DialogJournalRecvPymtDataGridView.IsCurrentCellDirty Then
                    DialogJournalRecvPymtDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                End If

                'Dim ItmIDIndex As Integer = Me.dgvItemID.DisplayIndex
                'Dim QntyIndex As Integer = Me.dgvQuantity.DisplayIndex
                'Dim PriceIndex As Integer = Me.dgvPrice.DisplayIndex
                ''Dim TotalIndex As Integer = Me.dgvTotal.DisplayIndex

                'Dim MyID As Integer = Me.DialogJournalRecvPymtDataGridView.CurrentRow.Cells(ItmIDIndex).Value
                'Dim myQuant As Double = Me.DialogJournalRecvPymtDataGridView.CurrentRow.Cells(QntyIndex).Value
                'Dim Price As Double = Me.DialogJournalRecvPymtDataGridView.CurrentRow.Cells(PriceIndex).Value

                'Dim BP As Double = 0.0
                'BP = myQuant * Price

                'Me.TotalAmtTextBox.Text = BP
                'Call FormatMe(Me.TotalAmtTextBox)

                'If Me.DialogJournalRecvPymtDataGridView.CurrentCell.ColumnIndex = ItmIDIndex Then

                'End If


                Call ChkRcvPymtValues()
                Call GetTotalPayments()

                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"
            End If

        End If


    End Sub

    Private Sub DialogJournalRecvPymtDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalRecvPymtDataGridView.CellEnter

        'Call ChkRcvPymtValues()
        'Call GetTotalPayments()

    End Sub

    Private Sub DialogJournalRecvPymtDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DialogJournalRecvPymtDataGridView.DataError

        'System.Console.Beep()
        'Me.MainStatusLabel.ForeColor = Color.Red
        'Me.MainStatusLabel.Text = "Invalid data entry RCV...!!"

    End Sub

    Private Sub DialogJournalRecvPymtDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogJournalRecvPymtDataGridView.GotFocus

        FormatMe(Me.TotalAmtTextBox)
        'If CDec(Me.TotalAmtTextBox.Text) = 0 Then
        '    System.Console.Beep()
        '    MDIAccounts.MainStatusLabel.Text = "Please Enter amount to pay!"
        '    Me.TotalAmtTextBox.Focus()
        '    Exit Sub
        'End If
    End Sub

    Private Sub DialogJournalRecvPymtDataGridView_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As EventArgs) Handles DialogJournalRecvPymtDataGridView.CurrentCellDirtyStateChanged

    End Sub


   '' Pay Bill Data Grid
    Private Sub DialogJournalPayBillDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalPayBillDataGridView.CellContentClick

    End Sub

    Private Sub DialogJournalPayBillDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalPayBillDataGridView.CellClick

    End Sub

    Private Sub DialogJournalPayBillDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalPayBillDataGridView.CellLeave

        If FrmShown = True Then

            If Me.DialogJournalPayBillDataGridView.IsCurrentCellInEditMode = True Then
                If DialogJournalPayBillDataGridView.IsCurrentCellDirty Then
                    DialogJournalPayBillDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                End If

                Call ChkBillPymtValues()
                Call GetTotalPayments()

                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"

            End If

        End If

    End Sub

    Private Sub DialogJournalPayBillDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalPayBillDataGridView.CellEnter

        'Call ChkBillPymtValues()
        'Call GetTotalPayments()

    End Sub

    Private Sub DialogJournalPayBillDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DialogJournalPayBillDataGridView.DataError

        'System.Console.Beep()
        'Me.MainStatusLabel.ForeColor = Color.Red
        'Me.MainStatusLabel.Text = "Invalid data entry BILL...!!"

    End Sub

    Private Sub DialogJournalPayBillDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogJournalPayBillDataGridView.GotFocus
        FormatMe(Me.TotalAmtTextBox)
        'If CDec(Me.TotalAmtTextBox.Text) = 0 Then
        '    System.Console.Beep()
        '    MDIAccounts.MainStatusLabel.Text = "Please Enter amount to pay!"
        '    Me.TotalAmtTextBox.Focus()
        '    Exit Sub
        'End If
    End Sub

    Private Sub DialogJournalPayBillDataGridView_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As EventArgs) Handles DialogJournalPayBillDataGridView.CurrentCellDirtyStateChanged

        'If DialogJournalPayBillDataGridView.IsCurrentCellDirty Then
        '    DialogJournalPayBillDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
        'End If

        'MainMDI.MainStatusLabel.ForeColor = Color.Black
        'MainMDI.MainStatusLabel.Text = "Ready"

        'Call ChkBillPymtValues()
        'Call GetTotalPayments()

    End Sub


    'Make Refund
    Private Sub MakeRefundDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles MakeRefundDataGridView.CellClick

        'Call ChkMakeRefValues()
        'MainMDI.MainStatusLabel.ForeColor = Color.Black
        'MainMDI.MainStatusLabel.Text = "Ready"

    End Sub

    Private Sub MakeRefundDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles MakeRefundDataGridView.CellContentClick

    End Sub

    Private Sub MakeRefundDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles MakeRefundDataGridView.CellEnter

        'Call ChkMakeRefValues()
        'Call GetTotalPayments()

        'MainMDI.MainStatusLabel.ForeColor = Color.Black
        'MainMDI.MainStatusLabel.Text = "Ready"

    End Sub

    Private Sub MakeRefundDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles MakeRefundDataGridView.CellLeave

        If FrmShown = True Then

            If Me.MakeRefundDataGridView.IsCurrentCellInEditMode = True Then
                If MakeRefundDataGridView.IsCurrentCellDirty Then
                    MakeRefundDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                End If

                Call ChkMakeRefValues()
                Call GetTotalPayments()

                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"

            End If

        End If

    End Sub

    Private Sub MakeRefundDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles MakeRefundDataGridView.DataError

    End Sub

    Private Sub MakeRefundDataGridView_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As EventArgs) Handles MakeRefundDataGridView.CurrentCellDirtyStateChanged

        'If MakeRefundDataGridView.IsCurrentCellDirty Then
        '    MakeRefundDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
        'End If

        'Call ChkMakeRefValues()
        'Call GetTotalPayments()

        'MainMDI.MainStatusLabel.ForeColor = Color.Black
        'MainMDI.MainStatusLabel.Text = "Ready"

    End Sub


    'Receive Refund
    Private Sub ReceiveRefundDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ReceiveRefundDataGridView.CellClick

        'Call ChkRcvRefValues()
        'MainMDI.MainStatusLabel.ForeColor = Color.Black
        'MainMDI.MainStatusLabel.Text = "Ready"

    End Sub

    Private Sub ReceiveRefundDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ReceiveRefundDataGridView.CellContentClick

    End Sub

    Private Sub ReceiveRefundDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ReceiveRefundDataGridView.CellEnter

        'Call ChkRcvRefValues()
        'Call GetTotalPayments()

        'MainMDI.MainStatusLabel.ForeColor = Color.Black
        'MainMDI.MainStatusLabel.Text = "Ready"

    End Sub

    Private Sub ReceiveRefundDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ReceiveRefundDataGridView.CellLeave

        If FrmShown = True Then

            If Me.ReceiveRefundDataGridView.IsCurrentCellInEditMode = True Then
                If ReceiveRefundDataGridView.IsCurrentCellDirty Then
                    ReceiveRefundDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                End If

                Call ChkRcvRefValues()
                Call GetTotalPayments()

                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"

            End If

        End If

    End Sub

    Private Sub ReceiveRefundDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ReceiveRefundDataGridView.DataError

    End Sub

    Private Sub ReceiveRefundDataGridView_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ReceiveRefundDataGridView.CurrentCellDirtyStateChanged

        'If MakeRefundDataGridView.IsCurrentCellDirty Then
        '    MakeRefundDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
        'End If

        'Call ChkRcvRefValues()
        'Call GetTotalPayments()

        'MainMDI.MainStatusLabel.ForeColor = Color.Black
        'MainMDI.MainStatusLabel.Text = "Ready"

    End Sub


    Private Sub ValidatePayment()

        Dim RwCount As Integer = 0
        Dim j As Integer = 0

        If _TransType = 3 Then 'Pay Bill
            RwCount = Me.DialogJournalPayBillDataGridView.RowCount
            Do While j < RwCount

                j += 1
            Loop

        ElseIf _TransType = 5 Then 'Receive Payment
            RwCount = Me.DialogJournalRecvPymtDataGridView.RowCount

        ElseIf _TransType = 22 Then 'Make Refund
            RwCount = Me.MakeRefundDataGridView.RowCount

        ElseIf _TransType = 23 Then 'Receive Refund
            RwCount = Me.ReceiveRefundDataGridView.RowCount

        End If
    End Sub


    Private Sub ChkRcvPymtValues()

        Try

            Dim rowCount As Integer
            rowCount = Me.DialogJournalRecvPymtDataGridView.RowCount

            Dim j As Integer = 0
            Do While j < rowCount

                If Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = True Then
                    Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).ReadOnly = False
                    Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Style.BackColor = Color.WhiteSmoke

                    'Check value
                    If Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value Is DBNull.Value Or Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value Is Nothing Then
                        Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = 0
                    End If

                Else
                    Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = 0
                    Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).ReadOnly = True
                    Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Style.BackColor = Color.Silver

                End If
                j += 1
            Loop

        Catch ex As Exception
            MsgBox("Error occurred! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub ChkBillPymtValues()

        Try

            Dim rowCount As Integer
            rowCount = Me.DialogJournalPayBillDataGridView.RowCount

            Dim j As Integer = 0
            Do While j < rowCount

                If Me.DialogJournalPayBillDataGridView(PayBillAppTo, j).Value = True Then
                    Me.DialogJournalPayBillDataGridView(PayBillPayment, j).ReadOnly = False
                    Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Style.BackColor = Color.WhiteSmoke

                    'Check value
                    If Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value Is DBNull.Value Or Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value Is Nothing Then
                        Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value = 0
                    End If

                Else
                    Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value = 0
                    Me.DialogJournalPayBillDataGridView(PayBillPayment, j).ReadOnly = True
                    Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Style.BackColor = Color.Silver

                End If
                j += 1
            Loop

        Catch ex As Exception
            MsgBox("Error occurred! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub ChkMakeRefValues()

        Try

            Dim rowCount As Integer
            rowCount = Me.MakeRefundDataGridView.RowCount

            Dim j As Integer = 0
            Do While j < rowCount

                If Me.MakeRefundDataGridView(MakeRefAppTo, j).Value = True Then
                    Me.MakeRefundDataGridView(MakeRefPayment, j).ReadOnly = False
                    Me.MakeRefundDataGridView(MakeRefPayment, j).Style.BackColor = Color.WhiteSmoke

                    'Check value
                    If Me.MakeRefundDataGridView(MakeRefPayment, j).Value Is DBNull.Value Or Me.MakeRefundDataGridView(MakeRefPayment, j).Value Is Nothing Then
                        Me.MakeRefundDataGridView(MakeRefPayment, j).Value = 0
                    End If

                Else
                    Me.MakeRefundDataGridView(MakeRefPayment, j).Value = 0
                    Me.MakeRefundDataGridView(MakeRefPayment, j).ReadOnly = True
                    Me.MakeRefundDataGridView(MakeRefPayment, j).Style.BackColor = Color.Silver

                End If
                j += 1
            Loop

        Catch ex As Exception
            MsgBox("Error occurred! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub ChkRcvRefValues()

        Try

            Dim rowCount As Integer
            rowCount = Me.ReceiveRefundDataGridView.RowCount

            Dim j As Integer = 0
            Do While j < rowCount

                If Me.ReceiveRefundDataGridView(RcvRefAppTo, j).Value = True Then
                    Me.ReceiveRefundDataGridView(RcvRefPayment, j).ReadOnly = False
                    Me.ReceiveRefundDataGridView(RcvRefPayment, j).Style.BackColor = Color.WhiteSmoke

                    'Check value
                    If Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value Is DBNull.Value Or Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value Is Nothing Then
                        Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value = 0
                    End If

                Else
                    Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value = 0
                    Me.ReceiveRefundDataGridView(RcvRefPayment, j).ReadOnly = True
                    Me.ReceiveRefundDataGridView(RcvRefPayment, j).Style.BackColor = Color.Silver

                End If
                j += 1
            Loop

        Catch ex As Exception
            MsgBox("Error occurred! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

#End Region

#Region "Journal Validation"
    Dim exists As Boolean = True

    Public Function CheckAccount() As Boolean
        Dim myAccID As Integer = GetCurrentAccountID()
        If myAccID = 54 Or myAccID = 53 Then exists = False
        Return exists
    End Function

    Private Function JournalValidate() As Boolean

        Select Case _TransType


            Case 1 'Invoice Customer

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.CustomerIDComboBox.Visible = True And Me.CustomerIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Customer to invoice to...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount - 1 = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No items listed ...!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

            Case 2 'Issue PO

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.SupplierIDComboBox.Visible = True And Me.SupplierIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Supplier ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount - 1 = 0 And Me.DialogJournalPLDataGridView.RowCount - 1 = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No Items or Expenses listed!"
                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                    'Profit and loss
                ElseIf PLGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

            Case 3 'Make Payment


                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.SupplierIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Supplier ...!"

                ElseIf Me.DepositedToComboBox.SelectedIndex = -1 And Not Me.InKindCheckBox.Checked Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Payment Account ...!"

                ElseIf Me.PymtMethodIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Payment Method ...!"

                ElseIf ChkMakePayGridValidate() = False And CheckAccount() = True Then
                    ' System.Console.Beep()
                    JournalValidate = False

                ElseIf MakePayGridValidate() = False And CheckAccount() = True Then
                    'System.Console.Beep()
                    JournalValidate = False
                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True

                End If

            Case 4 'Receive Bill

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.SupplierIDComboBox.Visible = True And Me.SupplierIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Supplier ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                ElseIf BillfrmPO = False And Me.DialogJournalBSDataGridView.RowCount - 1 = 0 And Me.DialogJournalPLDataGridView.RowCount - 1 = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No items or expenses listed ...!"

                ElseIf BillfrmPO = False And Me.DialogJournalBSDataGridView.RowCount = 0 And Me.DialogJournalPLDataGridView.RowCount = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No items or expenses listed ...!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                    'Profit and loss
                ElseIf PLGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else

                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True

                End If

            Case 5 'Receive Payment

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.CustomerIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Customer!"

                ElseIf Me.PymtMethodIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Payment Method ...!"

                ElseIf Me.DepositedToRadioButton.Checked = True And Me.DepositedToComboBox.SelectedIndex = -1 And Not Me.InKindCheckBox.Checked Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Account!"

                ElseIf ChkRcvPayGridValidate() = False And CheckAccount() = True Then
                    ' System.Console.Beep()
                    JournalValidate = False

                ElseIf RcvPayGridValidate() = False And CheckAccount() = True Then
                    'System.Console.Beep()
                    JournalValidate = False

                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

            Case 6 'Receive Items

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.SupplierIDComboBox.Visible = True And Me.SupplierIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Supplier ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount - 1 = 0 And Me.DialogJournalPLDataGridView.RowCount - 1 = 0 Then
                    MainMDI.StatusLabel.Text = "No items or expenses listed ...!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                    'Profit and loss
                ElseIf PLGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else

                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True

                End If

            Case 7 'Receive Sales Order

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.CustomerIDComboBox.Visible = True And Me.CustomerIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Customer ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                    'ElseIf Me.DialogJournalPONoTextBox.Text = "" Then
                    '    System.Console.Beep()
                    '    Me.DialogJournalPONoLabel.ForeColor = Color.Red
                    '    MainAccounts.MainStatusLabel.Text = "Specify PO No ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount - 1 = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No items listed ...!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False


                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

            Case 8 'Cash Sales

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.CustomerIDComboBox.Visible = True And Me.CustomerIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Customer ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                    'ElseIf Me.DialogJournalPONoTextBox.Text = "" Then
                    '    System.Console.Beep()
                    '    Me.DialogJournalPONoLabel.ForeColor = Color.Red
                    '    MainAccounts.MainStatusLabel.Text = "Specify PO No ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount - 1 = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No items listed ...!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

            Case 9 'Bank Deposit


            Case 10 'Bank Transfer

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to Transfer money from...!"

                ElseIf Me.DepositedToComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to Transfer money to...!"

                ElseIf Me.TotalAmtTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalTotalAmtLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Amount to Transfer...!"

                ElseIf IsNumeric(Me.TotalAmtTextBox.Text) = False Then
                    System.Console.Beep()
                    Me.DialogJournalTotalAmtLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Amount should be numerical...!"

                ElseIf Me.TotalAmtTextBox.Text <= 0 Then
                    System.Console.Beep()
                    Me.DialogJournalTotalAmtLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Amount to Transfer should be greater than 0...!"

                ElseIf Me.DialogJournalDatedDateTimePicker.Value > Date.Now() Then
                    System.Console.Beep()
                    Me.DialogJournalDatedLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Date of Transfer should not be in future...!"

                Else

                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True

                End If

            Case 11 'Issue Credit Memo

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.CustomerIDComboBox.Visible = True And Me.CustomerIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Customer ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                    'ElseIf Me.DialogJournalPONoTextBox.Text = "" Then
                    '    System.Console.Beep()
                    '    Me.DialogJournalPONoLabel.ForeColor = Color.Red
                    '    MainAccounts.MainStatusLabel.Text = "Specify PO No ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No items listed ...!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

            Case 12 'Debit Memo

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.SupplierIDComboBox.Visible = True And Me.SupplierIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Supplier ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                ElseIf Me.DialogJournalChequeNoTextBox.Visible = True And Me.DialogJournalChequeNoTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalChequeNoLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Cheque No ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount = 0 And Me.DialogJournalPLDataGridView.RowCount = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No Items or Expenses listed!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                    'PL
                ElseIf PLGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

            Case 13 'Stock Issuance

                If Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.CustomerIDComboBox.Visible = True And Me.CustomerIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Customer to Issue Item to...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount - 1 = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No items listed ...!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

            Case 14 'Cash Purchase

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.SupplierIDComboBox.Visible = True And Me.SupplierIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Supplier ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount - 1 = 0 And Me.DialogJournalPLDataGridView.RowCount - 1 = 0 Then
                    MainMDI.StatusLabel.Text = "No items or expenses listed ...!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                    'Profit and loss
                ElseIf PLGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else

                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True

                End If

            Case 15 'Direct Debit


            Case 16 'Capitalisation

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select the Source Account ...!"

                ElseIf Me.DepositedToComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select the Account to capitalise...!"

                ElseIf Me.TotalAmtTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalTotalAmtLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Amount to capitalise...!"

                ElseIf IsNumeric(Me.TotalAmtTextBox.Text) = False Then
                    System.Console.Beep()
                    Me.DialogJournalTotalAmtLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Amount should be numerical...!"

                ElseIf Me.TotalAmtTextBox.Text <= 0 Then
                    System.Console.Beep()
                    Me.DialogJournalTotalAmtLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Amount should be greater than 0...!"

                ElseIf Me.DialogJournalDatedDateTimePicker.Value > Date.Now() Then
                    System.Console.Beep()
                    Me.DialogJournalDatedLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Date  should not be in future...!"

                Else

                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True

                End If

            Case 17 'Amortisation

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select the Asset Account ...!"

                ElseIf Me.DepositedToComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select the Account to Amortise...!"

                ElseIf Me.TotalAmtTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalTotalAmtLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Amount to Amortise...!"

                ElseIf IsNumeric(Me.TotalAmtTextBox.Text) = False Then
                    System.Console.Beep()
                    Me.DialogJournalTotalAmtLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Amount should be numerical...!"

                ElseIf Me.TotalAmtTextBox.Text <= 0 Then
                    System.Console.Beep()
                    Me.DialogJournalTotalAmtLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Amount should be greater than 0...!"

                ElseIf Me.DialogJournalDatedDateTimePicker.Value > Date.Now() Then
                    System.Console.Beep()
                    Me.DialogJournalDatedLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Date  should not be in future...!"

                Else

                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True

                End If

            Case 18 'Bank Charges


            Case 19 'Bank Interest


            Case 20 'Issue Quotation

                If Me.ClassIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalClassIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Class ...!"

                ElseIf Me.CustomerIDComboBox.Visible = True And Me.CustomerIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Customer ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount - 1 = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No items listed ...!"

                    'Balance sheet
                ElseIf BSGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

            Case 21 'Write Cheque

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.SupplierIDComboBox.Visible = True And Me.SupplierIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Supplier ...!"

                ElseIf Me.DialogJournalAddressTextBox.Text = "" Then
                    System.Console.Beep()
                    Me.DialogJournalAddressLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Specify Address ...!"

                ElseIf Me.DialogJournalBSDataGridView.RowCount - 1 = 0 And Me.DialogJournalPLDataGridView.RowCount - 1 = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No items or expenses listed ...!"

                    'Balance sheet and Profit & loss
                ElseIf BSGridValidate() = False And PLGridValidate() = False Then
                    System.Console.Beep()
                    JournalValidate = False

                Else

                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True

                End If


            Case 22 'Make Refund

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.CustomerIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select customer ...!"

                ElseIf Me.DepositedToComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Payment Account ...!"

                ElseIf Me.PymtMethodIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Payment Method ...!"

                ElseIf ChkMakeRefGridValidate() = False Then
                    ' System.Console.Beep()
                    JournalValidate = False

                ElseIf MakeRefGridValidate() = False Then
                    ' System.Console.Beep()
                    JournalValidate = False
                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True

                End If


            Case 23 'Receive Refund

                If Me.AccountIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalAccountIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Account to be affected ...!"

                ElseIf Me.SupplierIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Supplier!"

                ElseIf Me.PymtMethodIDComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Payment Method ...!"

                ElseIf Me.DepositedToRadioButton.Checked = True And Me.DepositedToComboBox.SelectedIndex = -1 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Account!"

                ElseIf ChkRcvRefGridValidate() = False Then
                    ' System.Console.Beep()
                    JournalValidate = False

                ElseIf RcvRefGridValidate() = False Then
                    ' System.Console.Beep()
                    JournalValidate = False

                Else
                    MainMDI.StatusLabel.Text = "Ready"
                    JournalValidate = True
                End If

        End Select

    End Function

    Private Function BSGridValidate() As Boolean

        Dim Valid As Boolean = False

        Dim rowCount As Integer


        If _TransType = 11 Or _TransType = 12 Then
            rowCount = Me.DialogJournalBSDataGridView.RowCount
        ElseIf _TransType = 4 And BillfrmPO = True Then
            rowCount = Me.DialogJournalBSDataGridView.RowCount
        Else
            rowCount = Me.DialogJournalBSDataGridView.RowCount - 1
        End If

        If rowCount = 0 Then
            Valid = True
            Return Valid
            Exit Function
        End If

        Dim j As Integer = 0
        Do While j < rowCount
            Dim Myrow As MainDataSet.ItemsRow
            Dim MyID As Integer
            Dim MyItmTyp As Integer
            If Me.DialogJournalBSDataGridView(BSdItem, j).Value.ToString() <> Nothing Then
                MyID = Me.DialogJournalBSDataGridView(BSdItem, j).Value
                Myrow = Me.MyDataSet.Items.FindByItemID(MyID)
                MyItmTyp = Myrow.ItemTypeID

            End If

            If Me.DialogJournalBSDataGridView(BSdItem, j).Value.ToString() = Nothing Then
                Valid = False
                MainMDI.StatusLabel.Text = "Select Item in Items list (Row No: " & j + 1 & ") ...!"
                Exit Do
                Exit Function
            Else
                Valid = True
            End If

            If Me.DialogJournalBSDataGridView(BSdQuan, j).Value = 0 Then
                If MyItmTyp <> 4 And MyItmTyp <> 5 And MyItmTyp <> 6 And MyItmTyp <> 7 And MyItmTyp <> 8 Then
                    MainMDI.StatusLabel.Text = "Specify item Quantity in Items list (Row No: " & j + 1 & ") ...!"
                    Valid = False
                    Exit Do
                    Exit Function
                Else
                    Valid = True
                End If
            Else
                Valid = True
            End If

            If Me.DialogJournalBSDataGridView(BSdRate, j).Value = 0 Then
                If MyItmTyp <> 4 And MyItmTyp <> 5 And MyItmTyp <> 6 And MyItmTyp <> 7 And MyItmTyp <> 8 Then

                    MainMDI.StatusLabel.Text = "Specify item Rate in Items list (Row No: " & j + 1 & ") ...!"
                    Valid = False
                    Exit Do
                    Exit Function
                Else
                    Valid = True
                End If

            Else
                Valid = True
            End If

            j += 1
        Loop

        Return Valid

    End Function

    Private Function PLGridValidate() As Boolean

        Dim Valid As Boolean = False

        'Profit and loss
        Dim rowCount As Integer = 0
        If _TransType = 11 Or _TransType = 12 Then
            rowCount = Me.DialogJournalPLDataGridView.RowCount
        ElseIf _TransType = 4 And BillfrmPO = True Then
            rowCount = Me.DialogJournalPLDataGridView.RowCount
        Else
            rowCount = Me.DialogJournalPLDataGridView.RowCount - 1
        End If

        If rowCount = 0 Then
            Valid = True
            Return Valid
            Exit Function
        End If

        Dim j As Integer = 0
        Do While j < rowCount
            If Me.DialogJournalPLDataGridView(PLdDesc, j).Value Is DBNull.Value Then
                Me.DialogJournalPLDataGridView(PLdDesc, j).Value = " "
            End If

            If Me.DialogJournalPLDataGridView(PLdAct, j).Value.ToString() = Nothing Then
                Valid = False
                MainMDI.StatusLabel.Text = "Select Account in Expenses list (Row No: " & j + 1 & ") ...!"
                Exit Do
                Exit Function
            Else
                Valid = True
            End If

            If Me.DialogJournalPLDataGridView(PLdAmt, j).Value Is DBNull.Value Then
                MainMDI.StatusLabel.Text = "Specify Amount in Expenses list (Row No: " & j + 1 & ") ...!"
                Valid = False
                Exit Do
                Return Valid
                Exit Function
            Else
                Valid = True
            End If

            If Me.DialogJournalPLDataGridView(PLdAmt, j).Value.ToString() = "" Then
                MainMDI.StatusLabel.Text = "Specify Amount in Expenses list (Row No: " & j + 1 & ") ...!"
                Valid = False
                Exit Do
                Return Valid
                Exit Function
            Else
                Valid = True
            End If

            If Me.DialogJournalPLDataGridView(PLdAmt, j).Value.ToString() = 0 Then
                MainMDI.StatusLabel.Text = "Specify Amount in Expenses list (Row No: " & j + 1 & ") ...!"
                Valid = False
                Exit Do
                Return Valid
                Exit Function

            Else
                Valid = True
            End If

            j += 1
        Loop

        Return Valid

    End Function


    Private Function MakePayGridValidate() As Boolean

        Dim rowCount As Integer
        rowCount = Me.DialogJournalPayBillDataGridView.RowCount

        Dim j As Integer = 0
        Do While j < rowCount
            If Me.DialogJournalPayBillDataGridView(PayBillAppTo, j).Value = True Then
                'Check value
                If Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value Is DBNull.Value Or Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value Is Nothing Then
                    Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value = 0
                End If
                If Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value <= 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Payment should be greater than Zero!; (Row No: " & j + 1 & ")"
                    MakePayGridValidate = False
                    Exit Do
                    Exit Function
                    'ElseIf Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value > Me.DialogJournalPayBillDataGridView(PayBillAmtDue, j).Value Then
                    '    System.Console.Beep()
                    '    MDIAccounts.MainStatusLabel.Text = "Payment should not be greater than Amount Due!; (Row No: " & j + 1 & ")"
                    '    MakePayGridValidate = False
                    '    Exit Do
                    '    Exit Function
                Else
                    MakePayGridValidate = True
                End If

            Else
                MakePayGridValidate = True
            End If
            j += 1
        Loop

    End Function

    Private Function ChkMakePayGridValidate() As Boolean

        Dim rowCount As Integer = 0
        rowCount = Me.DialogJournalPayBillDataGridView.RowCount
        If rowCount = 0 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Bills to Pay!"
            ChkMakePayGridValidate = False
            Exit Function
        End If
        Dim count As Integer = 0
        Dim j As Integer = 0
        Do While j < rowCount
            If Me.DialogJournalPayBillDataGridView(PayBillAppTo, j).Value = True Then
                count += 1
            End If
            j += 1
        Loop
        If count > 0 Then
            ChkMakePayGridValidate = True
        Else
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Bill selected for payment!"
            ChkMakePayGridValidate = False
        End If

    End Function


    Private Function RcvPayGridValidate() As Boolean

        Dim rowCount As Integer
        rowCount = Me.DialogJournalRecvPymtDataGridView.RowCount

        Dim j As Integer = 0
        Do While j < rowCount
            If Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = True Then
                'Check value
                If Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value Is DBNull.Value Or Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value Is Nothing Then
                    Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = 0
                End If
                If Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value <= 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Payment should be greater than Zero!; (Row No: " & j + 1 & ")"
                    RcvPayGridValidate = False
                    Exit Do
                    Exit Function
                    'ElseIf Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value > Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, j).Value Then
                    '    System.Console.Beep()
                    '    MDIAccounts.MainStatusLabel.Text = "Payment should not be greater than Amount Due!; (Row No: " & j + 1 & ")"
                    '    RcvPayGridValidate = False
                    '    Exit Do
                    '    Exit Function
                Else
                    RcvPayGridValidate = True
                End If

            Else
                RcvPayGridValidate = True
            End If
            j += 1
        Loop

    End Function

    Private Function ChkRcvPayGridValidate() As Boolean

        Dim rowCount As Integer = 0
        rowCount = Me.DialogJournalRecvPymtDataGridView.RowCount
        If rowCount = 0 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Invoice to Receive Payment!"
            ChkRcvPayGridValidate = False
            Exit Function
        End If
        Dim count As Integer = 0
        Dim j As Integer = 0
        Do While j < rowCount
            If Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = True Then
                count += 1
            End If
            j += 1
        Loop

        If count > 0 Then
            ChkRcvPayGridValidate = True
        Else
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Invoice selected to Receive payment from!"
            ChkRcvPayGridValidate = False
        End If

    End Function



    Private Function MakeRefGridValidate() As Boolean

        Dim rowCount As Integer
        rowCount = Me.MakeRefundDataGridView.RowCount

        Dim j As Integer = 0
        Do While j < rowCount
            If Me.MakeRefundDataGridView(MakeRefAppTo, j).Value = True Then
                'Check value
                If Me.MakeRefundDataGridView(MakeRefPayment, j).Value Is DBNull.Value Or Me.MakeRefundDataGridView(MakeRefPayment, j).Value Is Nothing Then
                    Me.MakeRefundDataGridView(MakeRefPayment, j).Value = 0
                End If
                If Me.MakeRefundDataGridView(MakeRefPayment, j).Value <= 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Payment should be greater than Zero!; (Row No: " & j + 1 & ")"
                    MakeRefGridValidate = False
                    Exit Do
                    Exit Function
                ElseIf Me.MakeRefundDataGridView(MakeRefPayment, j).Value > Me.MakeRefundDataGridView(MakeRefAmtDue, j).Value Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Payment should be greater than Amount Due!; (Row No: " & j + 1 & ")"
                    MakeRefGridValidate = False
                    Exit Do
                    Exit Function
                Else
                    MakeRefGridValidate = True
                End If

            Else
                MakeRefGridValidate = True
            End If
            j += 1
        Loop

    End Function

    Private Function ChkMakeRefGridValidate() As Boolean

        Dim rowCount As Integer = 0
        rowCount = Me.MakeRefundDataGridView.RowCount
        If rowCount = 0 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Credit Memo to Refund!"
            ChkMakeRefGridValidate = False
            Exit Function
        End If
        Dim count As Integer = 0
        Dim j As Integer = 0
        Do While j < rowCount
            If Me.MakeRefundDataGridView(MakeRefAppTo, j).Value = True Then
                count += 1
            End If
            j += 1
        Loop
        If count > 0 Then
            ChkMakeRefGridValidate = True
        Else
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Credit Memo selected!"
            ChkMakeRefGridValidate = False
        End If

    End Function


    Private Function RcvRefGridValidate() As Boolean

        Dim rowCount As Integer
        rowCount = Me.ReceiveRefundDataGridView.RowCount

        Dim j As Integer = 0
        Do While j < rowCount
            If Me.ReceiveRefundDataGridView(RcvRefAppTo, j).Value = True Then
                'Check value
                If Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value Is DBNull.Value Or Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value Is Nothing Then
                    Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value = 0
                End If
                If Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value <= 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Payment should be greater than Zero!; (Row No: " & j + 1 & ")"
                    RcvRefGridValidate = False
                    Exit Do
                    Exit Function
                ElseIf Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value > Me.ReceiveRefundDataGridView(RcvRefAmtDue, j).Value Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Payment should be greater than Amount Due!; (Row No: " & j + 1 & ")"
                    RcvRefGridValidate = False
                    Exit Do
                    Exit Function
                Else
                    RcvRefGridValidate = True
                End If

            Else
                RcvRefGridValidate = True
            End If
            j += 1
        Loop

    End Function

    Private Function ChkRcvRefGridValidate() As Boolean

        Dim rowCount As Integer = 0
        rowCount = Me.ReceiveRefundDataGridView.RowCount
        If rowCount = 0 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Debit Memo to Receive Refund!"
            ChkRcvRefGridValidate = False
            Exit Function
        End If
        Dim count As Integer = 0
        Dim j As Integer = 0
        Do While j < rowCount
            If Me.ReceiveRefundDataGridView(RcvRefAppTo, j).Value = True Then
                count += 1
            End If
            j += 1
        Loop
        If count > 0 Then
            ChkRcvRefGridValidate = True
        Else
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Debit Memo selected!"
            ChkRcvRefGridValidate = False
        End If

    End Function


    Private Sub DialogJournalPymtMethodIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PymtMethodIDComboBox.SelectedIndexChanged

        Me.DialogJournalPymtMethodIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        Dim ID As Integer = 0
        If Me.PymtMethodIDComboBox.SelectedIndex > -1 And Me.PymtMethodIDComboBox.SelectedIndex < Pymtcount Then
            ID = GetCurrentPymtMethodID()
        End If

        If ID = 1 Then 'Cash
            Me.DialogJournalChequeNoTextBox.Visible = True
            Me.DialogJournalChequeNoLabel.Visible = True
            Me.DialogJournalChequeNoTextBox.Text = "CASH"
        ElseIf ID = 2 Then 'Cheque
            Me.DialogJournalChequeNoLabel.Text = "Cheque No:"
            Me.DialogJournalChequeNoTextBox.Visible = True
            Me.DialogJournalChequeNoLabel.Visible = True
        Else 'Bank Trasfer; Mpesa; Zap; Yu Cash; Orange Money etc 
            Me.DialogJournalChequeNoLabel.Text = "Trans Code:"
            Me.DialogJournalChequeNoTextBox.Visible = True
            Me.DialogJournalChequeNoLabel.Visible = True
            Me.DialogJournalChequeNoTextBox.Text = "MPESA"
        End If


        If Me.PymtMethodIDComboBox.SelectedIndex = Pymtcount Then
            Me.PymtMethodIDComboBox.SelectedIndex = -1
            Me.PymtMethodIDComboBox.Text = "-Select-"
            Exit Sub
        ElseIf Me.PymtMethodIDComboBox.SelectedIndex = Pymtcount + 1 Then

            Call AddMessage()

            Dim frm As New PaymentMethodDialog

            With frm

                .DataSource = .MyDataSet
                .PymtMethodID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadPymtMethodList()

        End If

    End Sub

    Private Sub DialogJournalAccountIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles AccountIDComboBox.GotFocus

        'Dim AccountID As Integer = Me.AccountIDComboBox.SelectedValue
        'Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        'Me.AccountIDComboBox.SelectedValue = AccountID

    End Sub

    Private Sub AccountIDComboBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AccountIDComboBox.Leave

        Select Case _TransType

            Case 10, 16, 17
                Me.DepositedToComboBox.Items.Clear()
                Call LoadDepositToList()

        End Select

    End Sub

    Private Sub DialogJournalAccountIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountIDComboBox.SelectedIndexChanged

        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        Me.DialogJournalAccountIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.AccountIDComboBox.SelectedIndex = Accountcount Then
            Me.AccountIDComboBox.SelectedIndex = -1
            Me.AccountIDComboBox.Text = "-Select Account-"
            Exit Sub

        ElseIf Me.AccountIDComboBox.SelectedIndex = Accountcount + 1 Then

            Call AddMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadAccountsList()

        Else

            Select Case _TransType
                Case 10, 16, 17

                    Call SourceAccountBal()
                    Call LoadDepositToList()

                Case Else

                    Dim MyAcID As Integer = GetCurrentAccountID()
                    Call GetCurrency(MyAcID)

            End Select

        End If


        'loading of the lists depending
        If _TransType = 10 Then
            Me.TotalAmtTextBox.Enabled = True

        End If

        'Ge the ActIID

        Dim myARID As Integer = GetCurrentAccountID()

        If myARID <> 53 And myARID <> 54 Then
            Call LoadSupplierList()
            Call LoadCustomerList()

            'GRID 
            If Me.InKindCheckBox.Checked Then
                If _TransType = 5 Then
                    Me.InKindReceiveSplitContainer.SplitterDistance = Me.DialogJournalTabControl.Height / 2
                    Me.InKindItemsTab.Controls.Add(Me.DialogJournalBSDataGridView)
                    Me.InKindServicesTab.Controls.Add(Me.DialogJournalPLDataGridView)
                    Me.JounalLabel.Text = "In Kind Receipt / Sponsors / CDF"
                    Me.CustomerIDComboBox.Text = "-Select Member/Customer-"
                    Me.DialogJournalCustomerSupplierLabel.Text = "Customer:"
                    Me.InKindReceiveSplitContainer.Panel2.Controls.Add(Me.DialogJournalRecvPymtDataGridView)
                    Me.DialogJournalRecvPymtDataGridView.Visible = True

                End If

                If _TransType = 3 Then
                    Me.InKindTabControl.TabPages.Remove(Me.InKindServicesTab)
                    Me.InKindPayBillSplitContainer.Panel1.Controls.Add(Me.InKindTabControl)
                    Me.InKindItemsTab.Controls.Add(Me.DialogJournalBSDataGridView)
                    Me.InKindPayBillSplitContainer.SplitterDistance = Me.DialogJournalTabControl.Height / 2
                    Me.JounalLabel.Text = "In Kind Payment"
                    Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
                    Me.SupplierIDComboBox.Text = "-Select Supplier-"
                    Me.InKindPayBillSplitContainer.Panel2.Controls.Add(Me.DialogJournalPayBillDataGridView)
                    Me.DialogJournalPayBillDataGridView.Visible = True

                End If


                Me.GroupWithUndepositedRadioButton.Visible = False
                Me.DepositedToRadioButton.Visible = False
                Me.DepositedToComboBox.Visible = False
                Me.DepositedToEditButton.Visible = False
                Me.DialogJournalDepositedToLabel.Visible = False
                Me.TotalAmtTextBox.Enabled = False

                'Call procedures
                Call ExpCalculate()
                Call ItemCalculate()
                Call BSTotal()
                Call PLTotal()

                TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                Me.TotalAmtTextBox.Text = TotalAmt

                Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                FormatMe(Me.TotalAmtTextBox)
                Call FormatItemsTab(ItmsTab)
                Call FormatExpTab(ExpTab)

            Else

                If FrmShown And Not FrmClosing Then Call UncheckControls()
                Me.DialogJournalPayBillDataGridView.Visible = True
                Me.DialogJournalRecvPymtDataGridView.Visible = True

            End If

            'LOAD LISTS ON THE SWITCH AR/AP
        Else

            'Load the All the names regardless and collapse grid

            If Me.InKindCheckBox.Checked Then
                If _TransType = 3 Then
                    Me.InKindTabControl.TabPages.Remove(Me.InKindServicesTab)
                    Me.InKindPayBillSplitContainer.Panel2.Controls.Remove(Me.DialogJournalPayBillDataGridView)
                    Me.DialogJournalPayBillDataGridView.Visible = False
                    Me.InKindPayBillSplitContainer.SplitterDistance = 5000
                    Me.JounalLabel.Text = "In-Kind Issuance"
                    Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                    Me.SupplierIDComboBox.Text = "-Select Member-"

                    'RESET PAYMENT GRID

                    Me.DialogPayBillBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And TransTypeID = 4 And Paid = False And AmtDue > 0 And TableID = 2 And NameID =" & 0.ToString())

                    Me.TotalAmtDueTextBox.Text = 0.0
                    Me.NewCreditsTextBox.Text = 0.0
                    Call FormatMe(Me.NewCreditsTextBox)
                    Call FormatMe(Me.TotalAmtDueTextBox)

                    Me.SupplierIDComboBox.Items.Clear()

                End If

                If _TransType = 5 Then

                    Me.InKindReceiveSplitContainer.SplitterDistance = 5000
                    Me.InKindItemsTab.Controls.Add(Me.DialogJournalBSDataGridView)
                    Me.InKindServicesTab.Controls.Add(Me.DialogJournalPLDataGridView)
                    Me.JounalLabel.Text = "In Kind Donaton"
                    Me.CustomerIDComboBox.Text = "-Select Member-"
                    Me.DialogJournalCustomerSupplierLabel.Text = "Member:"
                    Me.DialogJournalRecvPymtDataGridView.Visible = False
                    Me.InKindReceiveSplitContainer.Panel2.Controls.Remove(Me.DialogJournalRecvPymtDataGridView)

                    Me.TotalAmtDueTextBox.Text = 0.0
                    Me.NewCreditsTextBox.Text = 0.0
                    Call FormatMe(Me.NewCreditsTextBox)
                    Call FormatMe(Me.TotalAmtDueTextBox)

                    'RESET THE PAYMENTS GRID

                    Me.DialogRecvPymtBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And TransTypeID = 1 And AmtDue > 0 And Paid = False And TableID = 1 And NameID = " & 0)

                    Me.CustomerIDComboBox.Items.Clear()

                End If

                ''LOAD THE LIST/DISPOSE-LISTFORM-RESET LIST ITEMS


                Call FillCombo()


            Else



            End If

            'Call procedures
            Call ExpCalculate()
            Call ItemCalculate()
            Call BSTotal()
            Call PLTotal()

            TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
            Me.TotalAmtTextBox.Text = TotalAmt

            Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
            Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

            FormatMe(Me.TotalAmtTextBox)
            Call FormatItemsTab(ItmsTab)
            Call FormatExpTab(ExpTab)

            If _TransType = 10 Then
                Me.TotalAmtTextBox.Enabled = True

            End If
        End If


    End Sub

    Private Sub PymntMethod()
        If Me.InKindCheckBox.Checked Then
            Me.PymtMethodIDComboBox.Visible = False
            Me.DialogJournalPymtMethodIDLabel.Visible = False

        Else
            Me.PymtMethodIDComboBox.Visible = True
            Me.DialogJournalPymtMethodIDLabel.Visible = True

        End If
    End Sub

    Private Sub FillCombo()

        If _TransType = 5 Then
            f.FillCombo(Me.CustomerIDComboBox, "Customer", "CustomerID", valCustomerID, "Surname, FirstName", "isCustomer = True", False, True, True, "Customer")
            f.FillCombo(Me.CustomerIDComboBox, "Employee", "EmployeeID", valSupplierID, "Surname, FirstName", "isEmployee = True", False, True, True, "Employee")
            f.FillCombo(Me.CustomerIDComboBox, "Customer", "CustomerID", valCustomerID, "Surname, FirstName", "isMember = True", False, True, True, "Member")
            f.FillCombo(Me.CustomerIDComboBox, "Employee", "EmployeeID", valSupplierID, "Surname, FirstName", "isSupplier = True", False, True, True, "Supplier")
            f.FillCombo(Me.CustomerIDComboBox, "Other", "OtherID", valPayeeID, "FirstName, MiddleName, Surname", "", False, True)

        ElseIf _TransType = 3 Then
            f.FillCombo(Me.SupplierIDComboBox, "Customer", "CustomerID", valCustomerID, "Surname, FirstName", "isCustomer = True", False, True, True, "Customer")
            f.FillCombo(Me.SupplierIDComboBox, "Employee", "EmployeeID", valSupplierID, "Surname, FirstName", "isEmployee = True", False, True, True, "Employee")
            f.FillCombo(Me.SupplierIDComboBox, "Customer", "CustomerID", valCustomerID, "Surname, FirstName", "isMember = True", False, True, True, "Member")
            f.FillCombo(Me.SupplierIDComboBox, "Employee", "EmployeeID", valSupplierID, "Surname, FirstName", "isSupplier = True", False, True, True, "Supplier")
            f.FillCombo(Me.SupplierIDComboBox, "Other", "OtherID", valPayeeID, "FirstName, MiddleName, Surname", "", False, True)

        End If
    End Sub

    Private Sub GetCurrency(ByVal MyAcID As Integer)

        'Reset the CurrencyID
        FCurrencyID = 0
        Dim MyAcRow As MainDataSet.AccountsRow

        Dim CurrRow As MainDataSet.CurrencyRow
        CurrSymbl = "Ksh "
        Dim CurrID As Integer
        Dim ExchR As Double
        MyAcRow = Me.MyDataSet.Accounts.FindByAccountID(MyAcID)

        If MyAcRow Is Nothing Then 'hide the exchange rate
            ExRate = 1.0 'Default(Ksh)
            FCurrencyID = 0
            Me.ExchangeRateTextBox.Visible = False
            Me.ExchangeRateLabel.Visible = False
        Else
            If MyAcRow.Foreign = True Then
                CurrID = MyAcRow.CurrencyID
                ExchR = MyAcRow.ExchangeRate
                FCurrencyID = CurrID
                CurrRow = Me.MyDataSet.Currency.FindByCurrencyID(CurrID)
                CurrSymbl = CurrRow.Symbol

                Me.ExchangeRateTextBox.Visible = True
                Me.ExchangeRateLabel.Visible = True
                Me.ExchangeRateLabel.Text = "Ex Rate (" & CurrSymbl & ")"
                Me.ExchangeRateTextBox.Text = ExchR
                FormatMe(Me.ExchangeRateTextBox)
            Else
                ExRate = 1.0
                FCurrencyID = 0
                Me.ExchangeRateTextBox.Visible = False
                Me.ExchangeRateLabel.Visible = False
            End If
        End If

    End Sub

    Private Sub ClientLoad()

        If Me.AccountIDComboBox.SelectedValue = 21 Then 'AR

            If Me.CustomerIDComboBox.Visible = True Then
                Me.DialogJournalCustomerBindingSource.Filter = "ARID = 21"
                Me.CustomerIDComboBox.SelectedValue = 0
            End If

        ElseIf Me.AccountIDComboBox.SelectedValue = 33 Then 'AP

            If Me.SupplierIDComboBox.Visible = True Then
                Me.DialogJournalProviderBindingSource.Filter = "APID = 33"
                Me.SupplierIDComboBox.SelectedValue = 0
            End If

        Else
            Me.DialogJournalCustomerBindingSource.RemoveFilter()
            Me.DialogJournalProviderBindingSource.RemoveFilter()

        End If

    End Sub

    Private Sub DialogJournalClassIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles ClassIDComboBox.GotFocus

        'Dim ClassID As Integer = Me.ClassIDComboBox.SelectedValue
        'Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
        'Me.ClassIDComboBox.SelectedValue = ClassID

    End Sub

    Private Sub DialogJournalClassIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClassIDComboBox.SelectedIndexChanged

        Me.DialogJournalClassIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.ClassIDComboBox.SelectedIndex = Classcount Then
            Me.ClassIDComboBox.SelectedIndex = -1
            Me.ClassIDComboBox.Text = "-Select Class-"

        ElseIf Me.ClassIDComboBox.SelectedIndex = Classcount + 1 Then

            Call AddMessage()

            Dim frm As New ClassOfTransDialog

            With frm

                .DataSource = .MyDataSet
                .ClassID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadClassList()

        End If

    End Sub

    Private Sub DialogJournalCustomerIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles CustomerIDComboBox.GotFocus

        'Dim CustomerID As Integer = Me.CustomerIDComboBox.SelectedValue
        'Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        'Me.CustomerIDComboBox.SelectedValue = CustomerID

    End Sub

    Private Sub DialogJournalCustomerIDComboBox_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CustomerIDComboBox.SelectedValueChanged

        Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        Me.DialogJournalAddressTextBox.Clear()

        If Me.CustomerIDComboBox.SelectedIndex > -1 And Me.CustomerIDComboBox.SelectedIndex < Customercount Then

            If _TransType = 11 And _journalID = 0 Then
                Call LoadJournalList()
            End If

            Dim myAccID As Integer = GetCurrentAccountID()
            If myAccID <> 53 Then Call CustomerAddress()
        End If

        'ADD CODE TO CHECK THAT ACID AND PICK THE RIIGHT VALUE
        Dim AcctID As Integer = GetCurrentAccountID()

        If AcctID = 53 Then
            'If _TransType = 5 Then
            '    myComboTableName = f.SelectedTable(Me.SupplierIDComboBox)

            '    Select Case myComboTableName

            '        Case "Customer"
            '            _TableID = 1
            '            valCustomerID = f.SelectedID(Me.CustomerIDComboBox)

            '        Case "Other"
            '            _TableID = 9
            '            valPayeeID = f.SelectedID(Me.CustomerIDComboBox)

            '        Case "Employee"
            '            _TableID = 2

            '            valSupplierID = f.SelectedID(Me.CustomerIDComboBox)
            '    End Select

            'End If

            'If _TransType = 1 Or _TransType = 5 Then
            '    If _journalID = 0 Then
            '        Dim myID As Integer = GetCurrentCustomerID()

            '        Dim myAccID As Integer = GetCurrentAccountID()
            '        If myAccID <> 53 Then Call CustomerCredits(myID)
            '    End If

            'End If

            'If _TransType = 5 Then
            '    Dim myAccID As Integer = GetCurrentAccountID()
            '    If myAccID <> 53 Then Call GetTotalPayments()
            'End If

            'If ToInv = True Then
            '    Dim myID As Integer = GetCurrentCustomerID()
            '    Dim myAccID As Integer = GetCurrentAccountID()
            '    If myAccID <> 53 Then Call CustomerCredits(myID)
            'End If

        Else 'Other Normal Transactions


            If Me.CustomerIDComboBox.SelectedIndex = Customercount Then
                Me.CustomerIDComboBox.SelectedIndex = -1
                Me.CustomerIDComboBox.Text = "-Select Customer-"
                Exit Sub

            ElseIf Me.CustomerIDComboBox.SelectedIndex = Customercount + 1 Then

                Call AddMessage()
                Dim frm As New MemberDialog
                With frm
                    .DataSource = .MyDataSet
                    .CustomerID = 0
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False
                End With
                frm.ShowDialog()
                frm = Nothing
                Call LoadCustomerList()

            ElseIf Me.CustomerIDComboBox.SelectedIndex = Customercount + 2 Then

                Call AddMessage()
                Dim frm As New CustomerDialog
                With frm
                    .DataSource = .MyDataSet
                    .CustomerID = 0
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False
                End With
                frm.ShowDialog()
                frm = Nothing
                Call LoadCustomerList()

            Else

                If _TransType = 1 Or _TransType = 5 Then
                    If _journalID = 0 Then
                        Dim myID As Integer = GetCurrentCustomerID()

                        Dim myAccID As Integer = GetCurrentAccountID()
                        If myAccID <> 53 Then Call CustomerCredits(myID)
                    End If

                End If

                If _TransType = 5 Then
                    Dim myAccID As Integer = GetCurrentAccountID()
                    If myAccID <> 53 Then Call GetTotalPayments()
                End If

                If ToInv = True Then
                    Dim myID As Integer = GetCurrentCustomerID()
                    Dim myAccID As Integer = GetCurrentAccountID()
                    If myAccID <> 53 Then Call CustomerCredits(myID)
                End If

            End If
        End If





        If _journalID = 0 And _TransType = 5 Or _TransType = 23 Then
            'Me.DepositedToRadioButton.Checked = True
            'Me.DepositedToComboBox.Text = "-Select Account-"
        End If

    End Sub

    Private Sub DialogJournalCustomerIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerIDComboBox.SelectedIndexChanged

        'Call CustomerAddress()
        Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogJournalSupplierIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles SupplierIDComboBox.GotFocus

        'Dim SupplierID As Integer = Me.SupplierIDComboBox.SelectedValue
        'Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        'Me.SupplierIDComboBox.SelectedValue = SupplierID

    End Sub

    Private Sub DialogJournalSupplierIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SupplierIDComboBox.SelectedIndexChanged

        WithCredits = False
        CreditsBF = 0.0

        Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        Me.DialogJournalAddressTextBox.Clear()

        If Me.SupplierIDComboBox.SelectedIndex > -1 And Me.SupplierIDComboBox.SelectedIndex < Suppliercount Then

            If _TransType = 12 And _journalID = 0 Then
                Call LoadJournalList()
            End If
            If _TransType = 6 And _journalID = 0 Then
                Call ResetProcedure()
                If Me.InKindCheckBox.Checked Then
                    ReceiveItmsfromPO = False
                    Me.InvSalesNoLabel.Visible = False
                    Me.InvSaleNoComboBox.Visible = False
                End If
                If Not Me.InKindCheckBox.Checked Then Call getPOs()
            End If

            If _TransType = 4 And _journalID = 0 Then
                Call ResetProcedure()
                Call getPOandItemRec()
            End If
            Dim myAccID As Integer = GetCurrentAccountID()

            If myAccID <> 54 Then Call SupplierAddress()

        End If

        valAccountID = GetCurrentAccountID()

        If Not valAccountID = 54 Then

            If Me.SupplierIDComboBox.SelectedIndex = Suppliercount Then
                Me.SupplierIDComboBox.SelectedIndex = -1
                Me.SupplierIDComboBox.Text = "-Select Supplier-"
                Exit Sub
            ElseIf Me.SupplierIDComboBox.SelectedIndex = Suppliercount + 1 Then

                Call AddMessage()
                Dim frm As New SupplierDialog
                With frm
                    .DataSource = .MyDataSet
                    .SupplierID = 0
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False
                End With

                frm.ShowDialog()
                frm = Nothing
                Call LoadSupplierList()

            Else

                If _journalID = 0 And _TransType = 4 Then

                    Me.UnusedCreditsTextBox.Visible = True
                    Me.UnusedCreditsLabel.Visible = True
                    Dim MyID As Integer = GetCurrentSupplierID()

                    Dim myAccID As Integer = GetCurrentAccountID()

                    'Add Code to check the Account Selected 
                    If myAccID <> 54 Then Call SupplierCredits(MyID)

                End If

                If _TransType = 2 And Me.DialogJournalBillRecdCheckBox.Enabled = True And Me.DialogJournalBillRecdCheckBox.Checked = True Then

                    If FrmShown = True Then
                        Me.UnusedCreditsTextBox.Visible = True
                        Me.UnusedCreditsLabel.Visible = True
                        Dim MyID As Integer = GetCurrentSupplierID()
                        Dim myAccID As Integer = GetCurrentAccountID()
                        'Added code
                        If myAccID <> 54 Then Call SupplierCredits(MyID)
                    End If

                End If
            End If


        End If
      
        If _journalID = 0 And _TransType = 5 Or _TransType = 23 Then
            Me.DepositedToRadioButton.Checked = True
            Me.DepositedToComboBox.Text = "-Select Account-"
        End If

    End Sub

    Private Sub DialogJournalSupplierIDComboBox_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SupplierIDComboBox.SelectedValueChanged

        Me.DialogJournalCustomerSupplierLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.SupplierIDComboBox.SelectedIndex > -1 And Me.SupplierIDComboBox.SelectedIndex < Suppliercount Then

            If _TransType = 12 And _journalID = 0 Then
                Call LoadJournalList()
            End If

            Dim myAccID As Integer = GetCurrentAccountID()
            If myAccID <> 54 Then Call SupplierAddress()
        End If

    End Sub

    Private Sub CustomerAddress()

        Dim PostalCode As String = ""
        Dim Town As String = ""
        Dim POBox As String = ""

        'Dim i As Boolean = Me.DialogJournalPLDataGridView.Visible

        Dim CustID As Integer = GetCurrentCustomerID()

        Me.DialogJournalAddressTextBox.Text = ""
        Dim isApprovedSrch As String = ""

        Select Case CoProductID
            Case 1
                isApprovedSrch = "Approved IN (0, 1)"
            Case 2
                isApprovedSrch = "Approved = True"
        End Select


        If _TransType = 8 Or _TransType = 1 Or _TransType = 11 Then
            If con.State = ConnectionState.Open Then con.Close()
            Me.OtherMemberBindingSource.DataSource = myGetData("SELECT * FROM Customer WHERE CustomerID <> " & CustID & " ORDER BY CustomerDetails")
            If con.State = ConnectionState.Open Then con.Close()
            Me.OtherFamilyMembersBindingSource.DataSource = myGetData("SELECT * FROM OtherFamilyMembers WHERE MemberID = " & CustID & " ORDER BY ID")
            If con.State = ConnectionState.Open Then con.Close()
            Me.dgvID.Visible = False
            Me.dgvMemberID.Visible = False
        End If
        If _TransType = 5 Then


            Dim count As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim kdr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim str As String = "SELECT COUNT(*) AS RowCount FROM Journal WHERE  AccountID = 45 And TableID = 1 And TransTypeID = 16 And NameID = " & CustID

            rows.CommandText = str
            rows.Connection = con
            kdr = rows.ExecuteReader()
            Do While kdr.Read()
                count = kdr("RowCount")
                Exit Do
            Loop
            If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
            If con.State = ConnectionState.Closed Then con.Open()


            'CHECK THE OB
            'WHEN ADPAYMENT DONT LOAD/ EXPECT PAYMENT

            If count > 0 Then
                Me.DialogRecvPymtBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And TransTypeID = 1 And AmtDue > 0 And Paid = False And TableID = 1 And NameID = " & CustID)
            Else
                Me.DialogRecvPymtBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And TransTypeID IN(1, 16) And AmtDue > 0 And Paid = False And TableID = 1 And NameID = " & CustID)
            End If


            '  Me.DialogRecvPymtBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And TransTypeID IN(1, 16) And AmtDue > 0 And Paid = False And TableID = 1 And NameID = " & CustID)

            Call ChkRcvPymtValues()
            Call GetTotalPayments()

        End If


        If _TransType = 22 Then 'Make Refund

            'Me.MakeRefundBindingSource.Filter = "Active = True And Refundable = True And TransTypeID = 11 And AmtDue > 0 And TableID = 1 And NameID =" & CustID
            'Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)

            Me.MakeRefundBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And Refundable = True And TransTypeID = 11 And AmtDue > 0 And TableID = 1 And NameID =" & CustID.ToString())

            Call ChkMakeRefValues()
            Call GetTotalPayments()

        End If

        Dim dr As OleDbDataReader

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        If _TransType = 13 Then
            Dim CustomerAddress As New OleDbCommand("SELECT POBox, PostalCode, Town FROM Employee WHERE EmployeeID =" & CustID, con)
            dr = CustomerAddress.ExecuteReader()
            'check if there is an existing record
        Else
            Dim CustomerAddress As New OleDbCommand("SELECT POBox, PostalCode, Town FROM Customer WHERE CustomerID =" & CustID, con)
            dr = CustomerAddress.ExecuteReader()
            'check if there is an existing record
        End If

        Do While dr.Read()
            If Not dr("POBox") Is DBNull.Value Then POBox = dr("POBox")
            If Not dr("PostalCode") Is DBNull.Value Then PostalCode = dr("PostalCode")
            If Not dr("Town") Is DBNull.Value Then Town = dr("Town")
        Loop

        'close the dr
        dr.Close()
        con.Close() 'close connection

        'Customer Address
        Me.DialogJournalAddressTextBox.AppendText(POBox & "-" & PostalCode & vbCrLf & Town)

    End Sub

    Private Sub getPOs()

        Dim count As Integer = 0
        Dim myID As Integer = GetCurrentSupplierID()

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim str As String = "SELECT COUNT(*) AS RowCount FROM Journal WHERE Delivered = False And Active = True And IsMemo = False And TableID = 2 And TransTypeID = 2 And NameID = " & myID

        rows.CommandText = str
        rows.Connection = con
        dr = rows.ExecuteReader()
        Do While dr.Read()
            count = dr("RowCount")
            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If con.State = ConnectionState.Closed Then con.Open()



        If count > 0 Then

            Dim result As DialogResult

            result = MessageBox.Show("The selected supplier has " & count & " undelivered PO(s), Do you want to Receive items from these POs?", "Receive Items", MessageBoxButtons.YesNo)

            If result = Windows.Forms.DialogResult.Yes Then

                Me.DialogJournalClassIDLabel.Text = "Class :"
                Me.DialogJournalClassIDLabel.Visible = False
                Me.ClassIDComboBox.Visible = False
                Me.DialogJournalClassEditButton.Visible = False

                ReceiveItmsfromPO = True
                Me.InvSalesNoLabel.Text = "LPO"
                Me.InvSalesNoLabel.Visible = True
                Me.InvSaleNoComboBox.Visible = True
                Call LoadJournalList()

            Else

                Me.DialogJournalClassIDLabel.Text = "Class :"
                Me.DialogJournalClassIDLabel.Visible = True
                Me.ClassIDComboBox.Visible = True
                Me.DialogJournalClassEditButton.Visible = True

                ReceiveItmsfromPO = False
                Me.InvSalesNoLabel.Visible = False
                Me.InvSaleNoComboBox.Visible = False

            End If

        Else

            Me.DialogJournalClassIDLabel.Text = "Class :"
            Me.DialogJournalClassIDLabel.Visible = True
            Me.ClassIDComboBox.Visible = True
            Me.DialogJournalClassEditButton.Visible = True

            ReceiveItmsfromPO = False
            Me.InvSalesNoLabel.Visible = False
            Me.InvSaleNoComboBox.Visible = False

        End If

    End Sub

    Private Sub getPOandItemRec()

        Dim count As Integer = 0
        Dim myID As Integer = GetCurrentSupplierID()

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand

        Dim str As String = "SELECT COUNT(*) AS RowCount FROM Journal WHERE BillRecd = False And Active = True And IsMemo = False And TableID = 2 And NameID = " & myID & " And (TransTypeID = 6 Or TransTypeID = 2)"

        rows.CommandText = str
        rows.Connection = con
        dr = rows.ExecuteReader()
        Do While dr.Read()
            count = dr("RowCount")
            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If con.State = ConnectionState.Closed Then con.Open()

        If count > 0 Then

            Dim result As DialogResult

            result = MessageBox.Show("Do you want  to create Bill against PO/Items Receipt?", "Receive Items", MessageBoxButtons.YesNo)

            If result = Windows.Forms.DialogResult.Yes Then

                Me.DialogJournalClassIDLabel.Text = "Class :"
                Me.DialogJournalClassIDLabel.Visible = False
                Me.ClassIDComboBox.Visible = False
                Me.DialogJournalClassEditButton.Visible = False

                ' ReceiveItmsfromPO = True
                Me.InvSalesNoLabel.Text = "PO/Item Rec"
                Me.InvSalesNoLabel.Visible = True
                Me.InvSaleNoComboBox.Visible = True
                Call LoadJournalList()

                'Change the BS Grid Settings
                Me.DialogJournalBSDataGridView.AllowUserToAddRows = False
                Me.DialogJournalBSDataGridView.AllowUserToDeleteRows = False
                Me.DialogJournalBSDataGridRate.ReadOnly = True
                Me.DialogJournalBSDataGridQuan.ReadOnly = True
                Me.DialogJournalBSDataGridRate.DefaultCellStyle.BackColor = Color.Silver
                Me.DialogJournalBSDataGridQuan.DefaultCellStyle.BackColor = Color.Silver

                Me.DialogJournalBSDataGridItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                Me.DialogJournalBSDataGridItemID.DefaultCellStyle.BackColor = Color.Silver
                Me.DialogJournalBSDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                Me.DialogJournalBSDataGridTaxID.DefaultCellStyle.BackColor = Color.Silver

                'PL
                Me.DialogJournalPLDataGridView.AllowUserToAddRows = False
                Me.DialogJournalPLDataGridView.AllowUserToDeleteRows = False
                Me.DialogJournalPLDataGridAccountID.ReadOnly = True
                Me.DialogJournalPLDataGridDescription.ReadOnly = True
                Me.DialogJournalPLDataGridAmount.ReadOnly = True
                Me.DialogJournalPLDataGridTaxID.ReadOnly = True
                Me.DialogJournalPLDataGridAmount.DefaultCellStyle.BackColor = Color.Silver

                Me.DialogJournalPLDataGridAccountID.DefaultCellStyle.BackColor = Color.Silver
                Me.DialogJournalPLDataGridAccountID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                Me.DialogJournalPLDataGridDescription.DefaultCellStyle.BackColor = Color.Silver
                Me.DialogJournalPLDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                Me.DialogJournalPLDataGridTaxID.DefaultCellStyle.BackColor = Color.Silver

                'Show the Combobox to select the journal
                Me.InvSaleNoComboBox.Visible = True
                Me.InvSalesNoLabel.Text = "PO/Item Rec:"
                Me.InvSalesNoLabel.Visible = True

                BillfrmPO = True
                _Posting = False

            Else

                Me.DialogJournalClassIDLabel.Text = "Class :"
                Me.DialogJournalClassIDLabel.Visible = True
                Me.ClassIDComboBox.Visible = True
                Me.DialogJournalClassEditButton.Visible = True

                Call DirectBill()

            End If
        Else

            Me.DialogJournalClassIDLabel.Text = "Class :"
            Me.DialogJournalClassIDLabel.Visible = True
            Me.ClassIDComboBox.Visible = True
            Me.DialogJournalClassEditButton.Visible = True

            Call DirectBill()

        End If

    End Sub

    Private Sub DirectBill()

        Me.InvSalesNoLabel.Visible = False
        Me.InvSaleNoComboBox.Visible = False

        'Change the BS Grid Settings
        Me.DialogJournalBSDataGridView.AllowUserToAddRows = True
        Me.DialogJournalBSDataGridView.AllowUserToDeleteRows = True
        Me.DialogJournalBSDataGridRate.ReadOnly = False
        Me.DialogJournalBSDataGridQuan.ReadOnly = False
        Me.DialogJournalBSDataGridRate.DefaultCellStyle.BackColor = Color.WhiteSmoke
        Me.DialogJournalBSDataGridQuan.DefaultCellStyle.BackColor = Color.WhiteSmoke

        Me.DialogJournalBSDataGridItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        Me.DialogJournalBSDataGridItemID.DefaultCellStyle.BackColor = Color.WhiteSmoke
        Me.DialogJournalBSDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        Me.DialogJournalBSDataGridTaxID.DefaultCellStyle.BackColor = Color.WhiteSmoke

        'PL
        Me.DialogJournalPLDataGridView.AllowUserToAddRows = True
        Me.DialogJournalPLDataGridView.AllowUserToDeleteRows = True
        Me.DialogJournalPLDataGridAccountID.ReadOnly = False
        Me.DialogJournalPLDataGridDescription.ReadOnly = False
        Me.DialogJournalPLDataGridAmount.ReadOnly = False
        Me.DialogJournalPLDataGridTaxID.ReadOnly = False

        Me.DialogJournalPLDataGridAccountID.DefaultCellStyle.BackColor = Color.WhiteSmoke
        Me.DialogJournalPLDataGridAmount.DefaultCellStyle.BackColor = Color.WhiteSmoke

        Me.DialogJournalPLDataGridAccountID.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        Me.DialogJournalPLDataGridDescription.DefaultCellStyle.BackColor = Color.WhiteSmoke
        Me.DialogJournalPLDataGridTaxID.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        Me.DialogJournalPLDataGridTaxID.DefaultCellStyle.BackColor = Color.WhiteSmoke

        BillfrmPO = False
        _Posting = True

    End Sub

    Private Sub SupplierAddress()

        Dim PostalCode As String = ""
        Dim Town As String = ""
        Dim POBox As String = ""


        Dim SuppID As Integer = GetCurrentSupplierID()

        Me.DialogJournalAddressTextBox.Text = ""
        Dim isApprovedSrch As String = ""

        Select Case CoProductID
            Case 1
                isApprovedSrch = "Approved IN (0, 1)"
            Case 2
                isApprovedSrch = "Approved = True"
        End Select

        If _TransType = 3 Then 'Pay Bill

            Dim count As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim kdr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim str As String = "SELECT COUNT(*) AS RowCount FROM Journal WHERE AccountID = 46 And TableID = 2 And TransTypeID = 16 And NameID = " & SuppID

            rows.CommandText = str
            rows.Connection = con
            kdr = rows.ExecuteReader()
            Do While kdr.Read()
                count = kdr("RowCount")
                Exit Do
            Loop
            If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
            If con.State = ConnectionState.Closed Then con.Open()

            'Check if its Ob/Advanced Payments in Opening balances

            'Count > 0 then Only Bills
            If count > 0 Then
                Me.DialogPayBillBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE " & isApprovedSrch & " And Active = True And TransTypeID = 4 And Paid = False And AmtDue > 0 And TableID = 2 And NameID =" & SuppID.ToString())

            Else
                Me.DialogPayBillBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And TransTypeID IN(16, 4) And Paid = False And AmtDue > 0 And TableID = 2 And NameID =" & SuppID.ToString())

            End If

            Call ChkBillPymtValues()
            Call GetTotalPayments()

        End If

        If _TransType = 23 Then 'Receive Refund


            'Me.ReceiveRefundBindingSource.Filter = "Active = True And Refundable = True And TransTypeID = 12 And AmtDue > 0 And TableID = 2 And NameID =" & SuppID
            'Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)

            Me.ReceiveRefundBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE " & isApprovedSrch & " And Active = True And Refundable = True And TransTypeID = 12 And AmtDue > 0 And TableID = 2 And NameID =" & SuppID.ToString())

            Call ChkRcvRefValues()
            Call GetTotalPayments()

        End If

        Dim dr As OleDbDataReader

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        Dim SupplierAddress As New OleDbCommand("SELECT POBox, PostalCode, Town FROM Employee WHERE EmployeeID =" & SuppID, con)
        dr = SupplierAddress.ExecuteReader()
        'check if there is an existing record

        Do While dr.Read()
            If Not dr("POBox") Is DBNull.Value Then POBox = dr("POBox")
            If Not dr("PostalCode") Is DBNull.Value Then PostalCode = dr("PostalCode")
            If Not dr("Town") Is DBNull.Value Then Town = dr("Town")
        Loop

        'close the dr
        dr.Close()
        con.Close() 'close connection

        'Supplier Address
        Me.DialogJournalAddressTextBox.AppendText(POBox & "-" & PostalCode & vbCrLf & Town)

    End Sub

    Private Sub CustomerCredits(ByVal MyID As Integer)

        CreditsBF = 0.0
        Dim myAmt As Double = 0.0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader = Nothing
        Dim myRows As New OleDbCommand
        Dim Query As String = ""

        Query = "SELECT Amount FROM CustomerOverPayment WHERE CustomerID =" & MyID

        myRows.CommandText = Query
        myRows.Connection = con
        dr = myRows.ExecuteReader()

        Do While dr.Read()
            myAmt = 0.0
            If Not dr("Amount") Is DBNull.Value Then myAmt = dr("Amount")
            CreditsBF = myAmt
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        If CreditsBF > 0 Then

            Dim result As DialogResult

            result = MessageBox.Show("The selected customer has unused Credits (" & CurrSymbl & CreditsBF & "), Do you want to apply it on this?", "Unused Credits", MessageBoxButtons.YesNo)

            If result = Windows.Forms.DialogResult.Yes Then
                WithCredits = True
            Else
                WithCredits = False
                CreditsBF = 0.0
            End If
        Else
            WithCredits = False
            CreditsBF = 0.0
        End If
        Me.UnusedCreditsTextBox.Text = CreditsBF
        FormatMe(Me.UnusedCreditsTextBox)

    End Sub

    Private Sub SupplierCredits(ByVal MyID As Integer)

        CreditsBF = 0.0
        Dim myAmt As Double = 0.0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader = Nothing
        Dim myRows As New OleDbCommand
        Dim Query As String = ""

        Query = "SELECT Amount FROM SupplierOverPayment WHERE SupplierID =" & MyID

        myRows.CommandText = Query
        myRows.Connection = con
        dr = myRows.ExecuteReader()

        Do While dr.Read()
            myAmt = 0.0
            If Not dr("Amount") Is DBNull.Value Then myAmt = dr("Amount")
            CreditsBF = myAmt
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        If CreditsBF > 0 Then

            Dim result As DialogResult

            result = MessageBox.Show("The selected Supplier has unused Credits (" & CurrSymbl & CreditsBF & "), Do you want to apply it on this?", "Unused Credits", MessageBoxButtons.YesNo)

            If result = Windows.Forms.DialogResult.Yes Then
                WithCredits = True
            Else
                WithCredits = False
                CreditsBF = 0.0
            End If
        Else
            WithCredits = False
            CreditsBF = 0.0
        End If
        Me.UnusedCreditsTextBox.Text = CreditsBF
        FormatMe(Me.UnusedCreditsTextBox)

    End Sub

    Private Sub RemoveDrMeos()

        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Dim j As Integer = 0
        Dim Rowcount As Integer = Me.ReceiveRefundDataGridView.RowCount
        Do While j < Rowcount
            Dim JID As Integer = Me.ReceiveRefundDataGridView(RcvRefJID, j).Value
            Dim DrAmt As Double = Me.ReceiveRefundDataGridView(RcvRefAmtDue, j).Value
            Dim Row As MainDataSet.JournalRow
            Row = Me.MyDataSet.Journal.FindByJournalID(JID)

            j += 1
        Loop
    End Sub

    Private Sub DialogJournalTotalAmtTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TotalAmtTextBox.Leave

        FormatMe(TotalAmtTextBox)
        Try
            Select Case _TransType

                Case 10, 16, 17
                    If CDec(Me.SourceActBalTextBox.Text) < CDec(Me.TotalAmtTextBox.Text) Then
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "Amount should not be greater than the Source Account Balance!"
                        ' Me.TotalAmtTextBox.Focus()
                        Exit Select
                        Exit Sub
                    End If
            End Select


        Catch ex As Exception

        End Try

    End Sub
    Private Sub DialogJournalTotalAmtTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TotalAmtTextBox.TextChanged

        ValidateMe(TotalAmtTextBox)
        Me.DialogJournalTotalAmtLabel.ForeColor = Color.Black

        Select Case _TransType

            Case 10, 16, 17

                If Me.DepositedToComboBox.SelectedIndex = -1 Then
                    MainMDI.StatusLabel.Text = "Select the account first!"
                    Me.TotalAmtTextBox.Text = 0.0

                End If

            Case 3, 5

                Call GetTotalPayments()

        End Select

    End Sub
    Private Sub DialogJournalAddressTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalAddressTextBox.TextChanged

        Me.DialogJournalAddressLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub
    Private Sub DialogJournalDepositedToComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DepositedToComboBox.GotFocus

        'Dim DepositedToID As Integer = Me.DepositedToComboBox.SelectedValue
        'Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        'Me.DepositedToComboBox.SelectedValue = DepositedToID

    End Sub
    Private Sub DialogJournalDepositedToComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepositedToComboBox.SelectedIndexChanged

        Me.DialogJournalDepositedToLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.DepositedToComboBox.SelectedIndex = DepositTocount Then
            Me.DepositedToComboBox.SelectedIndex = -1
            Me.DepositedToComboBox.Text = "-Select Account-"
            Exit Sub

        ElseIf Me.DepositedToComboBox.SelectedIndex = DepositTocount + 1 Then

            Call AddMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = 0
                '.AccountTypeBindingSource.Filter = "AccountTypeID = 6"
                .AccountTypeID = 6
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDepositToList()

        Else

            Select Case _TransType
                Case 10, 16, 17
                    Call DestinyAccountBal()
            End Select

        End If

    End Sub
    Private Sub DialogJournalPONoTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalPONoTextBox.TextChanged

        Me.DialogJournalPONoLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub
    Private Sub DialogJournalChequeNoTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalChequeNoTextBox.TextChanged

        Me.DialogJournalChequeNoLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub
    Private Sub PayeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayeeIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.PayeeIDComboBox.SelectedIndex = Payeecount Then
            Me.PayeeIDComboBox.SelectedIndex = -1
            Me.PayeeIDComboBox.Text = "-Select Payee-"
            Exit Sub

        ElseIf Me.PayeeIDComboBox.SelectedIndex = Payeecount + 1 Then

            ClientCat = 0
            ClientSelect.ShowDialog()

            Select Case _SelectedClientID

                Case 1 'Customer

                    Call AddMessage()

                    Dim frm As New MemberDialog

                    With frm

                        .DataSource = .MyDataSet
                        .CustomerID = 0
                        'reset to NOT Clone, in case clone had been run before
                        .CloneCheckBox.Checked = False

                    End With

                    frm.ShowDialog()
                    frm = Nothing

                    Call LoadPayeeList()

                Case 2 'Supplier

                    Call AddMessage()

                    Dim frm As New SupplierDialog

                    With frm

                        .DataSource = .MyDataSet
                        .SupplierID = 0
                        'reset to NOT Clone, in case clone had been run before
                        .CloneCheckBox.Checked = False

                    End With

                    frm.ShowDialog()
                    frm = Nothing

                    Call LoadPayeeList()

                Case 8 'Staff

                    Call AddMessage()

                    Dim frm As New EmployeeDialog

                    With frm

                        .DataSource = .MyDataSet
                        .EmployeeID = 0
                        'reset to NOT Clone, in case clone had been run before
                        .CloneCheckBox.Checked = False

                    End With

                    frm.ShowDialog()
                    frm = Nothing

                    Call LoadPayeeList()

                Case 9 'Others

                    Call AddMessage()

                    Dim frm As New OtherDialog

                    With frm

                        .DataSource = .MyDataSet
                        .OtherID = 0
                        'reset to NOT Clone, in case clone had been run before
                        .CloneCheckBox.Checked = False

                    End With

                    frm.ShowDialog()
                    frm = Nothing

                    Call LoadPayeeList()

                Case Else 'No selction made

            End Select

        Else

            Dim MyID As Integer = GetCurrentPayeeID()
            Dim FileNam As String = Me.PayeeIDComboBox.Text
            Dim len As Integer = FileNam.Length
            Dim pos As Integer = FileNam.IndexOf("-") + 2
            Dim ext As String = ""
            If FileNam <> "" Then ext = FileNam.Substring(pos, len - pos)

            GetPayeeAddress(MyID, ext)

        End If

        Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

    End Sub

    Private Sub GetPayeeAddress(ByVal MyID As Integer, ByVal Ext As String)
        Try

            Me.DialogJournalAddressTextBox.Clear()

            Dim PayeePOBox As String = ""
            Dim PayeePostalCode As String = ""
            Dim PayeeTown As String = ""

            Select Case Ext
                Case "Employee"
                    Dim MyRow As MainDataSet.EmployeeRow
                    MyRow = Me.MyDataSet.Employee.FindByEmployeeID(MyID)

                    If MyRow.IsPOBoxNull = True Then
                    Else
                        PayeePOBox = MyRow.POBox
                    End If

                    If MyRow.IsPostalCodeNull = True Then
                    Else
                        PayeePostalCode = MyRow.PostalCode
                    End If

                    If MyRow.IsTownNull = True Then
                    Else
                        PayeeTown = MyRow.Town
                    End If

                    Me.DialogJournalAddressTextBox.AppendText(PayeePOBox & "-" & PayeePostalCode & vbCrLf & PayeeTown)

                Case "Other"
                    Dim MyRow As MainDataSet.OtherRow
                    MyRow = Me.MyDataSet.Other.FindByOtherID(MyID)

                    If MyRow.IsPOBoxNull = True Then
                    Else
                        PayeePOBox = MyRow.POBox
                    End If

                    If MyRow.IsPostalCodeNull = True Then
                    Else
                        PayeePostalCode = MyRow.PostalCode
                    End If

                    If MyRow.IsTownNull = True Then
                    Else
                        PayeeTown = MyRow.Town
                    End If

                    Me.DialogJournalAddressTextBox.AppendText(PayeePOBox & "-" & PayeePostalCode & vbCrLf & PayeeTown)

                Case "Supplier"
                    Dim MyRow As MainDataSet.ProviderRow
                    MyRow = Me.MyDataSet.Provider.FindByProviderID(MyID)

                    If MyRow.IsPOBoxNull = True Then
                    Else
                        PayeePOBox = MyRow.POBox
                    End If

                    If MyRow.IsPostalCodeNull = True Then
                    Else
                        PayeePostalCode = MyRow.PostalCode
                    End If

                    If MyRow.IsTownNull = True Then
                    Else
                        PayeeTown = MyRow.Town
                    End If

                    Me.DialogJournalAddressTextBox.AppendText(PayeePOBox & "-" & PayeePostalCode & vbCrLf & PayeeTown)

                Case "Customer"
                    Dim MyRow As MainDataSet.CustomerRow
                    MyRow = Me.MyDataSet.Customer.FindByCustomerID(MyID)

                    If MyRow.IsPOBoxNull = True Then
                    Else
                        PayeePOBox = MyRow.POBox
                    End If

                    If MyRow.IsPostalCodeNull = True Then
                    Else
                        PayeePostalCode = MyRow.PostalCode
                    End If

                    If MyRow.IsTownNull = True Then
                    Else
                        PayeeTown = MyRow.Town
                    End If

                    Me.DialogJournalAddressTextBox.AppendText(PayeePOBox & "-" & PayeePostalCode & vbCrLf & PayeeTown)

            End Select

        Catch ex As Exception

        End Try

    End Sub

#End Region

#Region "Load Combo List"

    Private Sub LoadAccountsList()

        'Comment
        'AccountID  =45:Advance Receipts; 46: Prepayment Account; 48:Stock on Loan; 

        Dim myID As Integer = 0
        Dim Nam As String = ""
        Dim AcNo As String = ""

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader = Nothing
        Dim myRows As New OleDbCommand
        Dim myStr As String = ""

        Dim item As ListItem 'this is a class file
        Accountcount = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables

            Me.AccountIDComboBox.Items.Clear()
            Me.AccountIDComboBox.BeginUpdate()
            Dim selIndex As Integer = 0


            Select Case _TransType

                Case 1, 5, 7, 11, 20, 22 'Customer


                    If Me.InKindCheckBox.Checked Then
                        myStr = "SELECT AccountID, Account, AccountNo FROM Accounts WHERE AccountID IN(11, 53)"
                        myRows.CommandText = myStr
                        myRows.Connection = con
                        dr = myRows.ExecuteReader()

                    Else
                        myStr = "SELECT AccountID, Account, AccountNo FROM Accounts WHERE AccountTypeID = 7 And AccountID <> 45 And AccountID <> 48 And AccountID <> 49"
                        myRows.CommandText = myStr
                        myRows.Connection = con
                        dr = myRows.ExecuteReader()
                    End If



                Case 2, 3, 4, 6, 12, 23 'Supplier

                    If Me.InKindCheckBox.Checked Then
                        myStr = "SELECT AccountID, Account, AccountNo FROM Accounts WHERE AccountID IN(21, 54)"
                        myRows.CommandText = myStr
                        myRows.Connection = con
                        dr = myRows.ExecuteReader()
                    Else
                        myStr = "SELECT AccountID, Account, AccountNo FROM Accounts WHERE AccountTypeID = 8 And AccountID <> 46"
                        myRows.CommandText = myStr
                        myRows.Connection = con
                        dr = myRows.ExecuteReader()
                    End If


                Case 8, 10 'Cash Sales

                    myStr = "SELECT AccountID, Account, AccountNo FROM Accounts WHERE AccountTypeID = 6"
                    myRows.CommandText = myStr
                    myRows.Connection = con
                    dr = myRows.ExecuteReader()

                Case 9 'Bank Deposit

                Case 13 'Stock Issuance

                Case 14 'Cash Purchase

                    myStr = "SELECT AccountID, Account, AccountNo FROM Accounts WHERE AccountTypeID = 6 And AccountID NOT IN (4, 77)"
                    myRows.CommandText = myStr
                    myRows.Connection = con
                    dr = myRows.ExecuteReader()

                Case 15 'Direct Debit

                Case 16 'Capitalisation

                    myStr = "SELECT AccountID, Account, AccountNo FROM Accounts WHERE AccountTypeID IN (3, 4, 6, 8) And AccountID <> 2 And AccountID <> 46"
                    myRows.CommandText = myStr
                    myRows.Connection = con
                    dr = myRows.ExecuteReader()

                Case 17 'Amortisation

                    myStr = "SELECT AccountID, Account, AccountNo FROM Accounts WHERE AccountTypeID IN (1, 2)"
                    myRows.CommandText = myStr
                    myRows.Connection = con
                    dr = myRows.ExecuteReader()

                Case 18 'Bank Charges

                Case 19 'Bank Interest

                Case 21 'Write Cheque

                    myStr = "SELECT AccountID, Account, AccountNo, AccountTypeID FROM Accounts WHERE AccountTypeID = 6 And AccountID <> 4"
                    myRows.CommandText = myStr
                    myRows.Connection = con
                    dr = myRows.ExecuteReader()


            End Select

            If Not dr Is Nothing And Not dr.IsClosed Then
                Do While dr.Read()
                    myID = 0
                    Nam = ""
                    AcNo = ""
                    If Not dr("AccountID") Is DBNull.Value Then myID = dr("AccountID")
                    If Not dr("Account") Is DBNull.Value Then Nam = dr("Account")
                    If Not dr("AccountNo") Is DBNull.Value Then AcNo = dr("AccountNo")

                    If AcNo.Length > 0 Then Nam = Nam & " - " & AcNo
                    item = New ListItem(Nam, myID)
                    Accountcount += 1
                    If myID = _TransAct Then selIndex = Accountcount
                    Me.AccountIDComboBox.Items.Add(item)
                Loop
                dr.Close()
            End If

            Select Case _TransType

                Case 10, 16, 17

                Case Else

                    'Me.AccountIDComboBox.Items.Add("   - - -   ")
                    'Me.AccountIDComboBox.Items.Add("Add Account...")

            End Select

            Me.AccountIDComboBox.EndUpdate()

            If _TransAct > 0 Then
                Me.AccountIDComboBox.SelectedIndex = selIndex - 1
            Else
                If Accountcount > 0 Then
                    Me.AccountIDComboBox.SelectedIndex = 0
                Else
                End If

            End If

            If _TransType = 5 And _TransType = 22 Then
                Me.AccountIDComboBox.SelectedIndex = -1
                Me.AccountIDComboBox.Text = "-Select Account-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Accounts", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    '' Get the ID of the currently selected Payee
    Private Function GetCurrentAccountID() As Integer
        If Me.AccountIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.AccountIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    '' Read records from database, format them, and load into combobox
    Private Sub LoadSupplierList()

        Dim SrchStr As String = ""
        Select Case _TransType
            Case 4, 3
                SrchStr = ""
            Case Else
                SrchStr = "isEmployee = False And isPayee = False"
        End Select

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        Dim item As ListItem 'this is a class file
        Suppliercount = 0
        Dim myRow As MainDataSet.EmployeeRow

        Try

            'due to foreign key constraints, must first need to clear up related tables
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.SupplierIDComboBox.Items.Clear()
            Me.SupplierIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If Me.AccountIDComboBox.SelectedIndex > -1 And Me.AccountIDComboBox.SelectedIndex < Accountcount Then

                Dim MyAPac As Integer = GetCurrentAccountID()
                Dim MyAcTypID As Integer = 0
                Dim MyAcRow As MainDataSet.AccountsRow
                Dim MyAcArray As Array = Me.MyDataSet.Accounts.Select("AccountID =" & MyAPac)
                For Each MyAcRow In MyAcArray
                    MyAcTypID = MyAcRow.AccountTypeID
                    Exit For
                Next

                If MyAcTypID = 8 Then 'AP

                    If SrchStr.Length > 0 Then SrchStr = SrchStr & " And "

                    For Each myRow In Me.MyDataSet.Employee.Select(SrchStr & Me.MyDataSet.Employee.APIDColumn.ColumnName & " = " & MyAPac, Me.MyDataSet.Employee.isSupplierColumn.ColumnName & " DESC, " & Me.MyDataSet.Employee.isEmployeeColumn.ColumnName & " DESC")

                        Dim Nam As String = ""
                        Dim Snam As String = ""
                        Dim Fnam As String = ""
                        Dim Mnam As String = ""
                        Dim CoNam As String = ""

                        If Not myRow.IsSurnameNull Then Snam = myRow.Surname
                        Nam = Snam

                        ' Add item to combobox
                        item = New ListItem(Nam, myRow.EmployeeID)
                        Dim isWho As String = ""
                        If myRow.isEmployee = True Then
                            If Not myRow.IsSurnameNull Then Fnam = myRow.FirstName
                            If Not myRow.IsMiddleNameNull Then Mnam = myRow.MiddleName
                            Nam = Fnam & " " & Mnam & " " & Snam
                            isWho = " - (Employee)"
                            item = New ListItem(Nam & isWho, myRow.EmployeeID)
                        End If

                        If myRow.isPayee = True Then
                            isWho = " - (Payee)"
                            item = New ListItem(Nam & isWho, myRow.EmployeeID)
                        End If

                        If myRow.isSupplier = True Then
                            If Not myRow.IsSurnameNull Then Fnam = myRow.FirstName
                            If Not myRow.IsMiddleNameNull Then Mnam = myRow.MiddleName
                            If Not myRow.IsCompanyNameNull Then CoNam = myRow.CompanyName
                            If CoNam.Length > 0 Then Nam = CoNam Else Nam = Fnam & " " & Mnam & " " & Snam
                            isWho = " - (Supplier)"
                            item = New ListItem(Nam & isWho, myRow.EmployeeID)
                        End If

                        Suppliercount += 1
                        If myRow.EmployeeID = _Supplier Then
                            selIndex = Suppliercount
                        End If

                        If Nam.Length > 0 Then Me.SupplierIDComboBox.Items.Add(item)

                    Next

                Else

                    For Each myRow In Me.MyDataSet.Employee.Select(SrchStr, Me.MyDataSet.Employee.isSupplierColumn.ColumnName & " DESC, " & Me.MyDataSet.Employee.isEmployeeColumn.ColumnName & " DESC")

                        Dim Nam As String = ""
                        Dim Snam As String = ""
                        Dim Fnam As String = ""
                        Dim Mnam As String = ""
                        Dim CoNam As String = ""

                        If Not myRow.IsSurnameNull Then Snam = myRow.Surname
                        Nam = Snam

                        ' Add item to combobox
                        item = New ListItem(Nam, myRow.EmployeeID)
                        Dim isWho As String = ""
                        If myRow.isEmployee = True Then
                            If Not myRow.IsSurnameNull Then Fnam = myRow.FirstName
                            If Not myRow.IsMiddleNameNull Then Mnam = myRow.MiddleName
                            Nam = Fnam & " " & Mnam & " " & Snam
                            isWho = " - (Employee)"
                            item = New ListItem(Nam & isWho, myRow.EmployeeID)
                        End If

                        If myRow.isPayee = True Then
                            isWho = " - (Payee)"
                            item = New ListItem(Nam & isWho, myRow.EmployeeID)
                        End If

                        If myRow.isSupplier = True Then
                            If Not myRow.IsSurnameNull Then Fnam = myRow.FirstName
                            If Not myRow.IsMiddleNameNull Then Mnam = myRow.MiddleName
                            If Not myRow.IsCompanyNameNull Then CoNam = myRow.CompanyName
                            If CoNam.Length > 0 Then Nam = CoNam Else Nam = Fnam & " " & Mnam & " " & Snam
                            isWho = " - (Supplier)"
                            item = New ListItem(Nam & isWho, myRow.EmployeeID)
                        End If

                        Suppliercount += 1
                        If myRow.EmployeeID = _Supplier Then
                            selIndex = Suppliercount
                        End If

                        If Nam.Length > 0 Then Me.SupplierIDComboBox.Items.Add(item)

                    Next

                End If

            Else

                For Each myRow In Me.MyDataSet.Employee.Select(SrchStr, Me.MyDataSet.Employee.isSupplierColumn.ColumnName & " DESC, " & Me.MyDataSet.Employee.isEmployeeColumn.ColumnName & " DESC")

                    Dim Nam As String = ""
                    Dim Snam As String = ""
                    Dim Fnam As String = ""
                    Dim Mnam As String = ""
                    Dim CoNam As String = ""

                    If Not myRow.IsSurnameNull Then Snam = myRow.Surname
                    Nam = Snam

                    ' Add item to combobox
                    item = New ListItem(Nam, myRow.EmployeeID)
                    Dim isWho As String = ""
                    If myRow.isEmployee = True Then
                        If Not myRow.IsSurnameNull Then Fnam = myRow.FirstName
                        If Not myRow.IsMiddleNameNull Then Mnam = myRow.MiddleName
                        Nam = Fnam & " " & Mnam & " " & Snam
                        isWho = " - (Employee)"
                        item = New ListItem(Nam & isWho, myRow.EmployeeID)
                    End If

                    If myRow.isPayee = True Then
                        isWho = " - (Payee)"
                        item = New ListItem(Nam & isWho, myRow.EmployeeID)
                    End If

                    If myRow.isSupplier = True Then
                        If Not myRow.IsSurnameNull Then Fnam = myRow.FirstName
                        If Not myRow.IsMiddleNameNull Then Mnam = myRow.MiddleName
                        If Not myRow.IsCompanyNameNull Then CoNam = myRow.CompanyName
                        If CoNam.Length > 0 Then Nam = CoNam Else Nam = Fnam & " " & Mnam & " " & Snam
                        isWho = " - (Supplier)"
                        item = New ListItem(Nam & isWho, myRow.EmployeeID)
                    End If

                    Suppliercount += 1
                    If myRow.EmployeeID = _Supplier Then
                        selIndex = Suppliercount
                    End If

                    If Nam.Length > 0 Then Me.SupplierIDComboBox.Items.Add(item)

                Next

            End If

            Me.SupplierIDComboBox.Items.Add("   - - -   ")
            Me.SupplierIDComboBox.Items.Add("Add Supplier...")
            Me.SupplierIDComboBox.EndUpdate()

            If _Supplier > 0 Then
                Me.SupplierIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.SupplierIDComboBox.SelectedIndex = -1
                Me.SupplierIDComboBox.Text = "-Select Supplier-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Supplier", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

   '' Get the ID of the currently selected Payee
    Private Function GetCurrentSupplierID() As Integer
        If Me.SupplierIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.SupplierIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    '' Read records from database, format them, and load into combobox
    '  Private Sub LoadCustomerList(Optional ByVal SearchOrder As Integer = 0)

    Private Sub LoadCustomerList(Optional ByVal MySendID As Integer = 0, Optional ByVal SearchOrder As Integer = 0, Optional ByVal SearchStr As String = "", Optional ByVal isSearch As Boolean = False)

        If MySendID > 0 Then
            _Customer = MySendID
        End If

        Dim item As ListItem 'this is a class file
        Customercount = 0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader = Nothing
        Dim myRows As New OleDbCommand
        Dim myStr As String = ""

        Dim Snam As String = ""
        Dim Fnam As String = ""
        Dim Mnam As String = ""

        Dim EmNo As String = ""
        Dim MebNo As String = ""
        Dim Nam As String = ""
        Dim CoNam As String = ""

        Dim IDNo As String = ""
        Dim isIDNo As Boolean = False
        Dim isMember As Boolean = False
        Dim isCustomer As Boolean = False
        Dim myID As Integer = 0

        Select Case _TransType

            Case 13 'Stock issuance

                Customercount = 0

                Try

                    Me.CustomerIDComboBox.Items.Clear()
                    Me.CustomerIDComboBox.BeginUpdate()

                    Dim selIndex As Integer = 0

                    myStr = "SELECT EmployeeID, Surname, FirstName, MiddleName, EmpNo FROM Employee WHERE isEmployee = True"
                    myRows.CommandText = myStr
                    myRows.Connection = con
                    dr = myRows.ExecuteReader()


                    If Not dr Is Nothing And Not dr.IsClosed Then

                        Do While dr.Read()
                            myID = 0
                            Nam = ""
                            Snam = ""
                            Fnam = ""
                            Mnam = ""
                            EmNo = ""
                            isMember = False
                            isCustomer = False

                            If Not dr("EmployeeID") Is DBNull.Value Then myID = dr("EmployeeID")
                            If Not dr("Surname") Is DBNull.Value Then Snam = dr("Surname")
                            If Not dr("FirstName") Is DBNull.Value Then Fnam = dr("FirstName")
                            If Not dr("MiddleName") Is DBNull.Value Then Mnam = dr("MiddleName")
                            If Not dr("EmpNo") Is DBNull.Value Then EmNo = dr("EmpNo")

                            Nam = Fnam & " " & Mnam & " " & Snam
                            If EmNo.Length > 0 Then Nam = Nam & " - " & EmNo

                            item = New ListItem(Nam, myID)
                            Customercount += 1
                            If myID = _Customer Then selIndex = Customercount
                            Me.CustomerIDComboBox.Items.Add(item)
                        Loop
                        dr.Close()

                    End If

                    Me.CustomerIDComboBox.EndUpdate()

                    If _Customer > 0 Then
                        Me.CustomerIDComboBox.SelectedIndex = selIndex - 1
                    Else
                        Me.CustomerIDComboBox.SelectedIndex = -1
                        Me.CustomerIDComboBox.Text = "-Select Employee-"

                    End If

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Load Employee", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                End Try

            Case Else

                Customercount = 0

                Try

                    Me.CustomerIDComboBox.Items.Clear()
                    Me.CustomerIDComboBox.BeginUpdate()

                    Dim selIndex As Integer = 0

                    If Me.AccountIDComboBox.SelectedIndex > -1 And Me.AccountIDComboBox.SelectedIndex < Accountcount Then

                        Dim MyAPac As Integer = GetCurrentAccountID()

                        Dim Query As String = "SELECT Count(*) AS RowCount FROM Accounts WHERE AccountTypeID = 7 And AccountID = " & MyAPac

                        If RecordCount(Query, "RowCount") > 0 Then
                            myStr = "SELECT CustomerID, RefNo, Surname, FirstName, MiddleName, CompanyName, isMember, isCustomer FROM Customer WHERE ARID = " & MyAPac & " ORDER BY FirstName ASC, isMember ASC, isCustomer ASC"
                        Else
                            myStr = "SELECT CustomerID, RefNo, Surname, FirstName, MiddleName, CompanyName, isMember, isCustomer FROM Customer ORDER BY FirstName ASC, isMember ASC, isCustomer ASC"
                        End If
                        myRows.CommandText = myStr
                        myRows.Connection = con
                        dr = myRows.ExecuteReader()

                    Else

                        myStr = "SELECT CustomerID, RefNo, Surname, FirstName, MiddleName, CompanyName, isMember, isCustomer FROM Customer ORDER BY FirstName ASc, isMember ASC, isCustomer ASC"
                        myRows.CommandText = myStr
                        myRows.Connection = con
                        dr = myRows.ExecuteReader()

                    End If



                    If Not dr Is Nothing And Not dr.IsClosed Then

                        Do While dr.Read()

                            myID = 0
                            Nam = ""
                            Snam = ""
                            Fnam = ""
                            Mnam = ""
                            CoNam = ""
                            MebNo = ""
                            IDNo = ""
                            isIDNo = False
                            isMember = False
                            isCustomer = False

                            If Not dr("CustomerID") Is DBNull.Value Then myID = dr("CustomerID")
                            If Not dr("CompanyName") Is DBNull.Value Then CoNam = dr("CompanyName")
                            If Not dr("Surname") Is DBNull.Value Then Snam = dr("Surname")
                            If Not dr("FirstName") Is DBNull.Value Then Fnam = dr("FirstName")
                            If Not dr("MiddleName") Is DBNull.Value Then Mnam = dr("MiddleName")
                            If Not dr("isMember") Is DBNull.Value Then isMember = dr("isMember")
                            If Not dr("isCustomer") Is DBNull.Value Then isCustomer = dr("isCustomer")
                            If Not dr("RefNo") Is DBNull.Value Then MebNo = dr("RefNo")

                            If isCustomer Then MebNo = ""

                            Nam = Fnam & " " & Mnam & " " & Snam

                            Select Case SearchOrder
                                Case 0
                                    If isMember Then
                                        Nam = MebNo & " - " & Fnam & " " & Mnam & " " & Snam
                                    End If
                                Case 1 'Sirname
                                    Nam = Snam & " " & Fnam & " " & Mnam
                                    If isMember Then Nam = Snam & " " & Fnam & " " & Mnam & " - " & MebNo
                                Case 2 'Firstname
                                    Nam = Fnam & " " & Mnam & " " & Snam
                                    If isMember Then Nam = Fnam & " " & Mnam & " " & Snam & " - " & MebNo
                                Case 3 'Middlename
                                    Nam = Mnam & " " & Fnam & " " & Snam
                                    If isMember Then Nam = Mnam & " " & Fnam & " " & Snam & " - " & MebNo
                            End Select

                            If isMember Then
                                Nam = Nam & " (Member)"
                            ElseIf isCustomer Then
                                Nam = Nam & " (Customer)"
                            Else

                            End If

                            'If CoNam.Length > 0 Then
                            '    Nam = CoNam
                            'Else
                            '    Nam = Fnam & " " & Mnam & " " & Snam
                            '    If IDNo.Length > 0 Then Nam = Nam & " (" & IDNo & ")"
                            'End If

                            item = New ListItem(Nam, myID)
                            Customercount += 1
                            If myID = _Customer Then selIndex = Customercount
                            Me.CustomerIDComboBox.Items.Add(item)

                        Loop
                        dr.Close()

                    End If

                    Me.CustomerIDComboBox.Items.Add("   - - -   ")
                    Me.CustomerIDComboBox.Items.Add("Add Member...")
                    Me.CustomerIDComboBox.Items.Add("Add Customer...")
                    Me.CustomerIDComboBox.EndUpdate()

                    If _Customer > 0 Then
                        Me.CustomerIDComboBox.SelectedIndex = selIndex - 1
                    Else
                        Me.CustomerIDComboBox.SelectedIndex = -1
                        Me.CustomerIDComboBox.Text = "-Select Member/Customer-"

                    End If

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Load Member/Customer", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                End Try


        End Select

    End Sub


    Private Function GetCurrentCustomerID() As Integer
        If Me.CustomerIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.CustomerIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadClassList()

        Dim item As ListItem 'this is a class file
        Classcount = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.ClassIDComboBox.Items.Count > 0 Then Me.ClassIDComboBox.Items.Clear()
            Me.ClassIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand

            Dim Str As String = "SELECT ClassID, ClassOfTrans FROM ClassOfTrans"

            If _TransType = 1 Or _TransType = 8 Then
                Str = "SELECT ItemID, ItemName FROM Items WHERE ItemTypeID = 1"
            End If

            If _TransType = 4 Or _TransType = 14 Or _TransType = 3 Or _TransType = 10 Then
                Str = "SELECT  * FROM Accounts WHERE AccountTypeID  = 5 And AccountID NOT IN (84, 85, 86, 87, 88)ORDER BY Account ASC"

            End If

            rows.CommandText = Str
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""

                If _TransType = 1 Or _TransType = 8 Then

                    If Not dr("ItemID") Is DBNull.Value Then MyID = dr("ItemID")
                    If Not dr("ItemName") Is DBNull.Value Then Nam = dr("ItemName")

                ElseIf _TransType = 4 Or _TransType = 14 Or _TransType = 3 Or _TransType = 10 Then

                    If Not dr("AccountID") Is DBNull.Value Then MyID = dr("AccountID")
                    If Not dr("Account") Is DBNull.Value Then Nam = dr("Account")

                Else
                    If Not dr("ClassID") Is DBNull.Value Then MyID = dr("ClassID")
                    If Not dr("ClassOfTrans") Is DBNull.Value Then Nam = dr("ClassOfTrans")


                End If

                item = New ListItem(Nam, MyID)
                Classcount += 1
                If MyID = _ClassofTrans Then selIndex = Classcount
                Me.ClassIDComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            'Me.ClassIDComboBox.Items.Add("   - - -   ")
            'Me.ClassIDComboBox.Items.Add("Add a new Class...")
            Me.ClassIDComboBox.EndUpdate()

            If _ClassofTrans > 0 Then
                Me.ClassIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.ClassIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Class", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentClassID() As Integer
        If Me.ClassIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.ClassIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadDepositToList()

        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        Dim item As ListItem 'this is a class file
        Dim str As String
        DepositTocount = 0
        Dim myRow As MainDataSet.AccountsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.DepositedToComboBox.Items.Clear()
            Me.DepositedToComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Accounts

                ' we want to display both the shortname and 
                ' the longname as a single item

                Select Case _TransType

                    Case 10, 16, 17

                        If Me.AccountIDComboBox.SelectedIndex > -1 Then
                            Dim SourcAc As Integer = GetCurrentAccountID()

                            If myRow.Account.Trim.Length > 0 And myRow.AccountTypeID = 6 And myRow.AccountID <> 4 And myRow.AccountID <> SourcAc And myRow.CompanyID = MyCompanyID Then 'AccountID 4: Undeposited Funds Account

                                str = " - " & myRow.AccountNo.Trim

                                ' Add item to combobox
                                item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                                DepositTocount += 1

                                If myRow.AccountID = _DepositTo Then
                                    selIndex = DepositTocount
                                End If

                                Me.DepositedToComboBox.Items.Add(item)

                            End If

                        End If

                    Case 1, 5, 23

                        If myRow.Account.Trim.Length > 0 And myRow.AccountTypeID = 6 AndAlso (myRow.CompanyID = MyCompanyID Or myRow.CompanyID = 0) Then 'AccountID 4: Undeposited Funds Account

                            str = " - " & myRow.AccountNo.Trim

                            ' Add item to combobox
                            item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                            DepositTocount += 1

                            If myRow.AccountID = _DepositTo Then
                                selIndex = DepositTocount
                            End If


                            Me.DepositedToComboBox.Items.Add(item)

                        End If

                    Case Else

                        If myRow.Account.Trim.Length > 0 And myRow.AccountTypeID = 6 And myRow.CompanyID = MyCompanyID Then 'AccountID 4: Undeposited Funds Account

                            str = " - " & myRow.AccountNo.Trim

                            ' Add item to combobox
                            item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                            DepositTocount += 1

                            If myRow.AccountID = _DepositTo Then
                                selIndex = DepositTocount
                            End If


                            Me.DepositedToComboBox.Items.Add(item)

                        End If

                End Select

            Next

            Select Case _TransType

                Case 10, 16, 17

                Case Else

                    Me.DepositedToComboBox.Items.Add("   - - -   ")
                    Me.DepositedToComboBox.Items.Add("Add a new Account...")

            End Select

            Me.DepositedToComboBox.EndUpdate()

            If _DepositTo > 0 Then
                Me.DepositedToComboBox.SelectedIndex = selIndex - 1
            Else
                Me.DepositedToComboBox.SelectedIndex = -1
                Me.DepositedToComboBox.Text = "-Select Account-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Accounts", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


    Private Function GetCurrentDepositToID() As Integer
        If Me.DepositedToComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.DepositedToComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadPymtMethodList()

        Dim item As ListItem 'this is a class file
        Pymtcount = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.PymtMethodIDComboBox.Items.Count > 0 Then Me.PymtMethodIDComboBox.Items.Clear()
            Me.PymtMethodIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim Str As String = "SELECT PymtMethodID, PymtMethod FROM PymtMethod"
            rows.CommandText = Str
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""
                If Not dr("PymtMethodID") Is DBNull.Value Then MyID = dr("PymtMethodID")
                If Not dr("PymtMethod") Is DBNull.Value Then Nam = dr("PymtMethod")

                item = New ListItem(Nam, MyID)
                Pymtcount += 1
                If MyID = _PymtID Then selIndex = Pymtcount
                Me.PymtMethodIDComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.PymtMethodIDComboBox.Items.Add("   - - -   ")
            Me.PymtMethodIDComboBox.Items.Add("Add New...")
            Me.PymtMethodIDComboBox.EndUpdate()


            If _PymtID > 0 Then
                Me.PymtMethodIDComboBox.SelectedIndex = selIndex - 1
            Else
                If LoginGroupID = 3 Or LoginGroupID = 5 Then Me.PymtMethodIDComboBox.SelectedIndex = 2 Else Me.PymtMethodIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Payment Method", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try
        If con.State = ConnectionState.Open Then con.Close()

    End Sub


    Private Function GetCurrentPymtMethodID() As Integer
        If Me.PymtMethodIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.PymtMethodIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadPayeeList()

        Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

        Dim item As ListItem 'this is a class file
        Payeecount = 0
        Dim myCustRow As MainDataSet.CustomerRow
        Dim mySuppRow As MainDataSet.EmployeeRow
        'Dim myStaffRow As MainDataSet.StaffRow
        Dim myOtherRow As MainDataSet.OtherRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

            Me.PayeeIDComboBox.Items.Clear()
            Me.PayeeIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            'Supplier
            For Each mySuppRow In Me.MyDataSet.Employee
                ' we want to display both the shortname and 
                ' the longname as a single item
                If mySuppRow.Surname.Trim.Length > 0 Then
                    ' Add item to combobox
                    Dim iswho As String = ""
                    If mySuppRow.isSupplier = True Then
                        iswho = mySuppRow.Surname.Trim & " " & mySuppRow.FirstName.Trim & " - Supplier"
                    End If

                    If mySuppRow.isEmployee = True Then
                        iswho = mySuppRow.Surname.Trim & " " & mySuppRow.FirstName.Trim & " - Employee"
                    End If

                    If mySuppRow.isPayee = True Then
                        iswho = mySuppRow.Surname.Trim & " - Payee"
                    End If

                    item = New ListItem(iswho, mySuppRow.EmployeeID)

                    Payeecount += 1
                    If mySuppRow.EmployeeID = _PayeeID Then
                        selIndex = Payeecount
                    End If
                    ' me.PayeeIDComboBox.
                    Me.PayeeIDComboBox.Items.Add(item)

                End If

            Next

            'Customer
            For Each myCustRow In Me.MyDataSet.Customer
                ' we want to display both the shortname and 
                ' the longname as a single item
                If myCustRow.Surname.Trim.Length > 0 Then
                    ' Add item to combobox
                    item = New ListItem(myCustRow.Surname.Trim & " " & myCustRow.FirstName.Trim & " - Customer", myCustRow.CustomerID)

                    Payeecount += 1
                    If myCustRow.CustomerID = _PayeeID Then
                        selIndex = Payeecount
                    End If
                    Me.PayeeIDComboBox.Items.Add(item)
                End If

            Next


            ''Staff
            'For Each myStaffRow In Me.MyDataSet.Staff
            '    ' we want to display both the shortname and 
            '    ' the longname as a single item
            '    If myStaffRow.Surname.Trim.Length > 0 Then
            '        ' Add item to combobox
            '        item = New ListItem(myStaffRow.Surname.Trim & " " & myStaffRow.FirstName.Trim & " - Staff", myStaffRow.StaffID)
            '        Payeecount += 1
            '        If myStaffRow.StaffID = _PayeeID Then
            '            selIndex = Payeecount
            '        End If
            '        Me.PayeeIDComboBox.Items.Add(item)
            '    End If

            'Next


            'Other
            For Each myOtherRow In Me.MyDataSet.Other
                ' we want to display both the shortname and 
                ' the longname as a single item
                If myOtherRow.Surname.Trim.Length > 0 Then
                    ' Add item to combobox
                    item = New ListItem(myOtherRow.Surname.Trim & " " & myOtherRow.FirstName.Trim & " - Other", myOtherRow.OtherID)
                    Payeecount += 1
                    If myOtherRow.OtherID = _PayeeID Then
                        selIndex = Payeecount
                    End If
                    Me.PayeeIDComboBox.Items.Add(item)
                End If

            Next


            Me.PayeeIDComboBox.Items.Add("   - - -   ")
            Me.PayeeIDComboBox.Items.Add("Add Payee...")
            Me.PayeeIDComboBox.EndUpdate()

            If _PayeeID > 0 Then
                Me.PayeeIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.PayeeIDComboBox.SelectedIndex = -1
                Me.PayeeIDComboBox.Text = "-Select Payee-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Payee", MessageBoxButtons.OK, MessageBoxIcon.Stop)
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


    Private Sub LoadJournalList()

        Dim item As ListItem 'this is a class file

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyCustID As Integer = GetCurrentCustomerID()
            Dim MySuppID As Integer = GetCurrentSupplierID()

            Me.InvSaleNoComboBox.Items.Clear()
            Me.InvSaleNoComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Dim myJNo As String = ""
            Dim myMemo As String = ""
            Dim myJID As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader = Nothing
            Dim myRows As New OleDbCommand
            Dim Query As String = ""
            Dim isApprovedSrch As String = ""
            Select Case CoProductID
                Case 1
                    isApprovedSrch = "Approved IN (0, 1)"
                Case 2
                    isApprovedSrch = "Approved = True"
            End Select

            If _TransType = 11 Then 'Credit Memo

                Query = "SELECT JournalID, JournalNo, Memo FROM Journal WHERE TransTypeID IN (8, 1) And Delivered = True And " & isApprovedSrch & " And NameID = " & MyCustID & " And [TableID] = " & _TableID & " And IsMemo = False"
                myRows.CommandText = Query
                myRows.Connection = con
                dr = myRows.ExecuteReader()

            ElseIf _TransType = 12 Then 'Debit Memo

                Query = "SELECT JournalID, JournalNo, Memo FROM Journal WHERE TransTypeID = (14, 2) And Delivered = True And " & isApprovedSrch & " And NameID = " & MySuppID & " And [TableID] = " & _TableID & " And IsMemo = False"
                myRows.CommandText = Query
                myRows.Connection = con
                dr = myRows.ExecuteReader()

            ElseIf _TransType = 6 Then 'Item Receipt

                Query = "SELECT JournalID, JournalNo, Memo FROM Journal WHERE TransTypeID = 2 And Delivered = False And " & isApprovedSrch & " And NameID = " & MySuppID & " And [TableID] = 2 And IsMemo = False"
                myRows.CommandText = Query
                myRows.Connection = con
                dr = myRows.ExecuteReader()

            ElseIf _TransType = 4 Then 'Bill

                Query = "SELECT JournalID, JournalNo, Memo FROM Journal WHERE BillRecd = False And NameID = " & MySuppID & " And [TableID] = 2 And IsMemo = False And (TransTypeID = 2 Or TransTypeID = 6)"
                myRows.CommandText = Query
                myRows.Connection = con
                dr = myRows.ExecuteReader()

            End If

            If Not dr Is Nothing And Not dr.IsClosed Then

                Do While dr.Read()
                    myMemo = ""
                    myJNo = ""
                    If Not dr("JournalID") Is DBNull.Value Then myJID = dr("JournalID")
                    If Not dr("JournalNo") Is DBNull.Value Then myJNo = dr("JournalNo")
                    If Not dr("Memo") Is DBNull.Value Then myMemo = dr("Memo")
                    item = New ListItem(myJNo & " - " & myMemo, myJID)
                    Journcount += 1
                    Me.InvSaleNoComboBox.Items.Add(item)
                Loop
                dr.Close()

            End If

            Me.InvSaleNoComboBox.EndUpdate()

            If _TransType = 11 Then 'Credit Memo
                Me.InvSaleNoComboBox.SelectedIndex = -1
                Me.InvSaleNoComboBox.Text = "-Select Receipt No.-"
            ElseIf _TransType = 12 Or _TransType = 6 Or _TransType = 4 Then
                Me.InvSaleNoComboBox.SelectedIndex = -1
                Me.InvSaleNoComboBox.Text = "-Select PO-"
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message, " Load Journals", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


    Private Function GetCurrentJournalID() As Integer
        If Me.InvSaleNoComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.InvSaleNoComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

#Region "Others"

    Private Sub SourceAccountBal()

        Dim TotalBal As Double = 0.0
        Dim myAmt As Double = 0.0
        Dim DrCrID As Integer = 0
        Dim ActID As Integer = GetCurrentAccountID()
        Dim ClasID As Integer = GetCurrentClassID()

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand

        Dim Str As String = "SELECT Amount, DrCrID FROM ActPosting WHERE AccountID = " & ActID

        'If Not ActID = 4 Then
        '    Str = "SELECT Amount, DrCrID FROM ActPosting WHERE AccountID = " & ActID & " And ClassID = 4"
        'End If
        rows.CommandText = Str
        rows.Connection = con
        dr = rows.ExecuteReader()

        Do While dr.Read()
            myAmt = 0.0

            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Amount") Is DBNull.Value Then myAmt = dr("Amount")

            If DrCrID = 1 Then 'Debit
                TotalBal += myAmt
            ElseIf DrCrID = 2 Then 'Credit
                TotalBal -= myAmt
            End If

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If con.State = ConnectionState.Open Then con.Close()

        Me.SourceActBalTextBox.Text = TotalBal
        Me.DestinyActTextBox.Text = 0
        Call FormatMe(Me.SourceActBalTextBox)
        Call FormatMe(Me.DestinyActTextBox)

    End Sub

    Private Sub DestinyAccountBal()

        Dim TotalBal As Double = 0.0
        Dim myAmt As Double = 0.0
        Dim DrCrID As Integer = 0
        Dim ActID As Integer = GetCurrentDepositToID()


        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand

        Dim Str As String = "SELECT Amount, DrCrID FROM ActPosting WHERE AccountID = " & ActID

        rows.CommandText = Str
        rows.Connection = con
        dr = rows.ExecuteReader()

        Do While dr.Read()
            myAmt = 0.0

            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Amount") Is DBNull.Value Then myAmt = dr("Amount")

            If DrCrID = 1 Then 'Debit
                TotalBal += myAmt
            ElseIf DrCrID = 2 Then 'Credit
                TotalBal -= myAmt
            End If

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If con.State = ConnectionState.Open Then con.Close()

        Me.DestinyActTextBox.Text = TotalBal
        Call FormatMe(Me.DestinyActTextBox)

    End Sub

    Private Sub DialogJournalTabControl_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogJournalTabControl.SelectedIndexChanged

        Me.DialogJournalPLDataGridJournalPLID.Visible = False
        Me.DialogJournalBSDataGridJournalBSID.Visible = False
        Me.DialogJournalRecvPymtDataGridJournalID.Visible = False
        Me.DialogJournalPayBillDataGridJournalID.Visible = False

    End Sub

    Private Sub MemoriseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MemoriseToolStripMenuItem.Click

        _Posting = False
        'Save the Journal First
        Call SaveMemorisedProcedure()

    End Sub

    Private Sub GroupWithUndepositedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupWithUndepositedRadioButton.CheckedChanged


        Select Case _TransType

            Case 5, 8, 23

                If Me.GroupWithUndepositedRadioButton.Checked = True Then

                    Me.DepositedToComboBox.Enabled = False
                    Me.DepositedToEditButton.Enabled = False
                    Me.DepositedToComboBox.SelectedIndex = -1
                    Me.DepositedToComboBox.Text = ""

                Else

                    Me.DepositedToComboBox.Enabled = True
                    Me.DepositedToEditButton.Enabled = True
                    Me.DepositedToComboBox.SelectedIndex = -1
                    Me.DepositedToComboBox.Text = " -Select Account- "

                End If

        End Select

    End Sub

    Private Sub DepositedToRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepositedToRadioButton.CheckedChanged

        Select Case _TransType

            Case 5, 8, 23

                If Me.DepositedToRadioButton.Checked = True Then

                    Me.DepositedToComboBox.Enabled = True
                    Me.DepositedToEditButton.Enabled = True
                    Me.DepositedToComboBox.SelectedIndex = -1
                    Me.DepositedToComboBox.Text = " -Select Account- "

                Else

                    Me.DepositedToComboBox.Enabled = False
                    Me.DepositedToEditButton.Enabled = False
                    Me.DepositedToComboBox.SelectedIndex = -1
                    Me.DepositedToComboBox.Text = ""

                End If

        End Select

    End Sub

    Private Sub InvSaleNoComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InvSaleNoComboBox.SelectedIndexChanged

        If Me.InvSaleNoComboBox.SelectedIndex > -1 Then

            ItmTransType = 0
            Dim MyID As Integer = GetCurrentJournalID()

            Me.DialogJournalBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE JournalID = " & MyID)
            Me.DialogJournalBSBindingsource.DataSource = myGetData("SELECT * FROM JournalBS WHERE JournalID = " & MyID)
            Me.DialogJournalPLBindingsource.DataSource = myGetData("SELECT * FROM JournalPL WHERE JournalID = " & MyID)

            Me.DialogJournalBindingSource.Filter = "JournalID =" & MyID
            Me.DialogJournalBSBindingsource.Filter = "JournalID =" & MyID
            Me.DialogJournalPLBindingsource.Filter = "JournalID =" & MyID

            If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
            And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then
                'Call procedures
                Call ExpCalculate()
                Call ItemCalculate()
                Call BSTotal()
                Call PLTotal()

                TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                Me.TotalAmtTextBox.Text = TotalAmt

                Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                FormatMe(Me.TotalAmtTextBox)
                Call FormatItemsTab(ItmsTab)
                Call FormatExpTab(ExpTab)

            End If

            Call FormatMe(Me.SourceActBalTextBox)
            Call FormatMe(Me.DestinyActTextBox)
            Call FormatMe(TotalAmtTextBox)

            Me.DialogJournalMemoTextBox.Text = ""

            Select Case _TransType
                Case 4

                    Me.DialogJournalMemoTextBox.Text = "Bill on " & Me.JournalNoTextBox.Text

                    If con.State = ConnectionState.Closed Then con.Open()
                    Dim dr As OleDbDataReader
                    Dim rws As New OleDbCommand
                    Dim str As String = ""
                    str = "SELECT TransTypeID FROM Journal WHERE JournalID = " & MyID
                    rws.CommandText = str
                    rws.Connection = con
                    dr = rws.ExecuteReader()
                    Do While dr.Read()
                        If Not dr("TransTypeID") Is DBNull.Value Then ItmTransType = dr("TransTypeID")
                        Exit Do
                    Loop
                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                    rws.Dispose()
                    If con.State = ConnectionState.Open Then con.Close()

                Case 6

                    Me.DialogJournalMemoTextBox.Text = "Receive items on " & Me.JournalNoTextBox.Text
                    If Me.DialogJournalBillRecdCheckBox.Checked = True Then
                        Me.DialogJournalBillRecdCheckBox.Enabled = False
                    Else
                        Me.DialogJournalBillRecdCheckBox.Enabled = True
                    End If

                Case 11

                    Me.DialogJournalMemoTextBox.Text = "Contribution Reversal on " & Me.JournalNoTextBox.Text

                Case 12

                    Me.DialogJournalMemoTextBox.Text = "Dr Memo on " & Me.JournalNoTextBox.Text

            End Select

            Call GetItemCodes()

        End If

    End Sub

    Private Sub DialogJournalBSDataGridView_RowLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalBSDataGridView.RowLeave
        'MsgBox("Ooh No!")
        'DialogJournalBSDataGridView.Focus()
    End Sub

    Private Sub DeleteRowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteRowToolStripMenuItem.Click

        Try


            If Not Me.InKindCheckBox.Checked Then
                Dim RowsNo As Integer

                If _TransType = 11 Or _TransType = 12 Then
                    RowsNo = Me.DialogJournalBSDataGridView.RowCount
                ElseIf _TransType = 4 And BillfrmPO = True Then
                    RowsNo = Me.DialogJournalBSDataGridView.RowCount
                Else
                    RowsNo = Me.DialogJournalBSDataGridView.RowCount - 1
                End If

                If Me.DialogJournalSaveCloseButton.Enabled = False Then
                    MainMDI.StatusLabel.Text = "You are not allow do delete any Record"
                    Exit Try
                    Exit Sub
                End If

                If _TransType = 1 And _journalID > 0 Then
                    Dim MyJRow As MainDataSet.JournalRow
                    MyJRow = Me.MyDataSet.Journal.FindByJournalID(_journalID)
                    Dim TAmt As Double = MyJRow.TotalAmt 'Total Amount
                    Dim DAmt As Double = MyJRow.AmtDue 'Amount Due
                    If DAmt <> TAmt Then 'Paid
                        MainMDI.StatusLabel.Text = "You are not allow do delete any Record"
                        Exit Try
                        Exit Sub
                    Else 'Not Paid
                        'Move to the next line
                    End If

                End If

                If RowsNo > 0 Then
                    Dim result As DialogResult

                    result = MessageBox.Show("Are you sure you want to delete the Current Row?  " & _
                    "You cannot undo once deleted.", _
                    "Delete Row", _
                    MessageBoxButtons.YesNo, _
                    MessageBoxIcon.Question, _
                    MessageBoxDefaultButton.Button2)

                    If result = Windows.Forms.DialogResult.Yes Then

                        'Temporarily Delete the Stock
                        If _journalID > 0 And Me.CloneCheckBox.Checked = False Then

                            Dim BSItemID As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSdItem).Value
                            Dim BSID As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSdJBSID).Value

                            Dim ItmTypeID As Integer = 0
                            Dim NewCon As New OleDbConnection(GetConString)
                            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
                            Dim dr As OleDbDataReader
                            Dim Rows As New OleDbCommand

                            Dim myStr As String = "SELECT ItemTypeID FROM Items WHERE ItemID = " & BSItemID
                            Rows.CommandText = myStr
                            Rows.Connection = NewCon
                            dr = Rows.ExecuteReader()
                            Do While dr.Read()
                                If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypeID = dr("ItemTypeID")
                                Exit Do
                            Loop


                            If ItmTypeID = 2 Or ItmTypeID = 1 Then
                                Dim MyStkRow As MainDataSet.StockRow
                                Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
                                Dim MyStkArray As Array = Me.MyDataSet.Stock.Select("JournalBSID =" & BSID & "And JournalID =" & _journalID)

                                'JournalBS
                                Dim MyJBSRow As MainDataSet.JournalBSRow
                                Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
                                Dim MyJBSArray As Array = Me.MyDataSet.JournalBS.Select("JournalBSID =" & BSID & "And ItemID =" & BSItemID)

                                If MyStkArray.Length > 0 Or MyJBSArray.Length > 0 Then

                                    Select Case _TransType

                                        Case 1, 8 'Invoice & Cash Sales Reduces the PO there4 deleting will Icrease the PO (Same as writing Cr Memo)

                                            For Each MyStkRow In MyStkArray
                                                Dim rtnID As Integer = MyStkRow.RtnBSID
                                                Dim Quan As Integer = MyStkRow.Quantity
                                                Dim MyAffectedStkRow As MainDataSet.StockRow
                                                Dim MyAffectedStockArray As Array = Me.MyDataSet.Stock.Select("JournalBSID =" & rtnID & "And ItemID =" & BSItemID)
                                                For Each MyAffectedStkRow In MyAffectedStockArray
                                                    If MyAffectedStkRow.Quantity <> MyAffectedStkRow.StockBal Then
                                                        MyAffectedStkRow.StockBal += Quan
                                                    End If

                                                Next
                                                MyStkRow.Delete() 'Delete the row
                                                Dim rowsAffected As Integer = 0
                                                rowsAffected = Me.StockTableAdapter.Update(Me.MyDataSet.Stock)

                                            Next


                                            'Deal with BS also here

                                            For Each MyJBSRow In MyJBSArray
                                                Dim rtnID As Integer = MyJBSRow.JournalBSID
                                                Dim Quan As Integer = MyJBSRow.Quan
                                                Dim MyAffectedStkRow As MainDataSet.JournalBSRow
                                                Dim MyAffectedJournalBSArray As Array = Me.MyDataSet.JournalBS.Select("JournalBSID =" & BSID & "And ItemID =" & BSItemID)
                                                For Each MyAffectedStkRow In MyAffectedJournalBSArray
                                                    If MyAffectedStkRow.Quan = 1 Then
                                                        MyAffectedStkRow.Quan = 0
                                                    End If

                                                Next
                                                MyJBSRow.Delete() 'Delete the row

                                                Dim rowsAffected As Integer = 0
                                                rowsAffected = Me.JournalBSTableAdapter.Update(Me.MyDataSet.JournalBS)


                                            Next
                                        Case 2, 14

                                            For Each MyStkRow In MyStkArray

                                                'If MyStkRow.Quantity <> MyStkRow.StockBal Then

                                                'End If

                                                MyStkRow.Delete() 'Delete the row
                                                Dim rowsAffected As Integer = 0
                                                rowsAffected = Me.StockTableAdapter.Update(Me.MyDataSet.Stock)

                                            Next

                                        Case 11 'Cr Memo Increases the POs Quantity there4 deleting will Decrease PO

                                            For Each MyStkRow In MyStkArray
                                                Dim rtnID As Integer = MyStkRow.RtnBSID
                                                Dim Quan As Integer = MyStkRow.Quantity
                                                Dim MyAffectedStkRow As MainDataSet.StockRow
                                                Dim MyAffectedStockArray As Array = Me.MyDataSet.Stock.Select("JournalBSID =" & rtnID & "And ItemID =" & BSItemID)
                                                For Each MyAffectedStkRow In MyAffectedStockArray
                                                    If MyAffectedStkRow.Quantity <> MyAffectedStkRow.StockBal Then
                                                        MyAffectedStkRow.StockBal -= Quan
                                                    End If

                                                Next
                                                MyStkRow.Delete() 'Delete the row
                                            Next

                                        Case 12 'Dr Memo reduces the POs Quantity there4 deleting will Increase PO

                                            For Each MyStkRow In MyStkArray
                                                Dim rtnID As Integer = MyStkRow.RtnBSID
                                                Dim Quan As Integer = MyStkRow.Quantity
                                                Dim MyAffectedStkRow As MainDataSet.StockRow
                                                Dim MyAffectedStockArray As Array = Me.MyDataSet.Stock.Select("JournalBSID =" & rtnID & "And ItemID =" & BSItemID)
                                                For Each MyAffectedStkRow In MyAffectedStockArray
                                                    If MyAffectedStkRow.Quantity <> MyAffectedStkRow.StockBal Then
                                                        MyAffectedStkRow.StockBal += Quan
                                                    End If

                                                Next
                                                MyStkRow.Delete() 'Delete the row
                                            Next

                                    End Select

                                End If


                            End If

                        End If

                        ' Me.Validate()
                        Me.DialogJournalBSDataGridView.Rows.Remove(Me.DialogJournalBSDataGridView.CurrentRow)

                        'Me.DialogJournalBSBindingsource.RemoveCurrent()
                        'the record will be updated on saving

                        MainMDI.StatusLabel.Text = "Row Successfully Removed"

                    End If

                Else
                    Call NoRecordMessage()
                End If


                If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
            And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then

                    'Call procedures
                    Call ExpCalculate()
                    Call ItemCalculate()
                    Call BSTotal()
                    Call PLTotal()

                    TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                    Me.TotalAmtTextBox.Text = TotalAmt

                    TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                    Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                    Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                    Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                    FormatMe(Me.TotalAmtTextBox)
                    Call FormatItemsTab(ItmsTab)
                    Call FormatExpTab(ExpTab)

                End If

            Else

                If Me.DialogJournalBSDataGridView.CurrentRow.IsNewRow = False Then
                    Dim result As DialogResult

                    result = MessageBox.Show("Are you sure you want to Remove the Current Row?  " & _
                    "You cannot undo once deleted.", _
                    "Delete Row", _
                    MessageBoxButtons.YesNo, _
                    MessageBoxIcon.Question, _
                    MessageBoxDefaultButton.Button2)

                    If result = Windows.Forms.DialogResult.Yes Then
                        Me.Validate()
                        Me.DialogJournalBSDataGridView.Rows.Remove(Me.DialogJournalBSDataGridView.CurrentRow)
                        MainMDI.StatusLabel.Text = "Row Successfully Removed"

                        'Call procedures
                        Call ExpCalculate()
                        Call ItemCalculate()
                        Call BSTotal()
                        Call PLTotal()

                        TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                        Me.TotalAmtTextBox.Text = TotalAmt

                        TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                        Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                        Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                        Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                        FormatMe(Me.TotalAmtTextBox)
                        Call FormatItemsTab(ItmsTab)
                        Call FormatExpTab(ExpTab)
                    End If

                Else
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "You cannot delete an empty row!"
                End If


            End If



        Catch ex As Exception
            MessageBox.Show("Problem Deleting Row: " & ex.Message, "Delete Row!")
        End Try

    End Sub

    Private Sub DeletePLRowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeletePLRowToolStripMenuItem.Click

        Try

            Dim RowsNo As Integer
            If _TransType = 11 Or _TransType = 12 Then
                RowsNo = Me.DialogJournalPLDataGridView.RowCount
            ElseIf _TransType = 4 And BillfrmPO = True Then
                RowsNo = Me.DialogJournalPLDataGridView.RowCount
            Else
                RowsNo = Me.DialogJournalPLDataGridView.RowCount - 1
            End If

            If Me.DialogJournalSaveCloseButton.Enabled = False Then
                MainMDI.StatusLabel.Text = "You are not allow do delete any Record"
                Exit Try
                Exit Sub
            End If

            If _TransType = 1 And _journalID > 0 Then
                Dim MyJRow As MainDataSet.JournalRow
                MyJRow = Me.MyDataSet.Journal.FindByJournalID(_journalID)
                Dim TAmt As Double = MyJRow.TotalAmt 'Total Amount
                Dim DAmt As Double = MyJRow.AmtDue 'Amount Due
                If DAmt <> TAmt Then 'Paid
                    MainMDI.StatusLabel.Text = "You are not allow do delete any Record"
                    Exit Try
                    Exit Sub
                Else 'Not Paid
                    'Move to the next line
                End If

            End If

            If RowsNo > 0 Then
                Dim result As DialogResult

                result = MessageBox.Show("Are you sure you want to delete the Current Row Entry?  " & _
                "You cannot undo once deleted.", _
                "Delete Row Entry", _
                MessageBoxButtons.YesNo, _
                MessageBoxIcon.Question, _
                MessageBoxDefaultButton.Button2)

                If result = Windows.Forms.DialogResult.Yes Then

                    'Delete here
                    If _journalID > 0 Or Me.CloneCheckBox.Checked Then

                        Dim PLID As Integer = Me.DialogJournalPLDataGridView.CurrentRow.Cells(Me.DialogJournalPLDataGridJournalPLID.DisplayIndex).Value
                        Dim Ks As Integer = DeleteRecordSQL("JournalPL", "JournalPLID = " & PLID)
                    End If
                    Me.Validate()
                    Me.DialogJournalPLBindingsource.RemoveCurrent()
                    'the record will be updated on saving

                    MainMDI.StatusLabel.Text = "Row Successfully Removed"

                End If

            Else
                Call NoRecordMessage()
            End If


            If Not Me.InKindCheckBox.Checked Then
                If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
                      And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then

                    'Call procedures
                    Call ExpCalculate()
                    Call ItemCalculate()
                    Call BSTotal()
                    Call PLTotal()

                    TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                    Me.TotalAmtTextBox.Text = TotalAmt

                    TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                    Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                    Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                    Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                    FormatMe(Me.TotalAmtTextBox)
                    Call FormatItemsTab(ItmsTab)
                    Call FormatExpTab(ExpTab)

                End If
            Else

                'Call procedures
                Call ExpCalculate()
                Call ItemCalculate()
                Call BSTotal()
                Call PLTotal()

                TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                Me.TotalAmtTextBox.Text = TotalAmt

                TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                FormatMe(Me.TotalAmtTextBox)
                Call FormatItemsTab(ItmsTab)
                Call FormatExpTab(ExpTab)

            End If


        Catch ex As Exception
            MessageBox.Show("Problem Deleting Row: " & ex.Message, "Delete Row!")
        End Try

    End Sub

    Private Sub ViewGroupItemsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewGroupItemsToolStripMenuItem.Click

        Dim myID As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSdItem).Value
        Dim frm As New GroupItemList

        With frm

            .DataSource = .MyDataSet
            .GroupID = myID

        End With

        frm.ShowDialog()

        frm = Nothing

    End Sub

    Private Sub ExchangeRateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ExchangeRateTextBox.Leave
        FormatMe(Me.ExchangeRateTextBox)
    End Sub

    Private Sub ExchangeRateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExchangeRateTextBox.TextChanged

        ValidateMe(Me.ExchangeRateTextBox)
    End Sub

#End Region

    Private Sub DialogJournalBillRecdCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalBillRecdCheckBox.CheckedChanged

        WithCredits = False
        CreditsBF = 0.0
        Me.UnusedCreditsTextBox.Text = CreditsBF
        FormatMe(Me.UnusedCreditsTextBox)

        'Check whether the Supplier has Unused Credits
        If Me.DialogJournalBillRecdCheckBox.Checked = True And Me.DialogJournalBillRecdCheckBox.Enabled = True Then
            If FrmShown = True Then

                Me.UnusedCreditsTextBox.Visible = True
                Me.UnusedCreditsLabel.Visible = True
                Dim MyID As Integer = GetCurrentSupplierID()
                Call SupplierCredits(MyID)

            Else

                Me.UnusedCreditsTextBox.Visible = False
                Me.UnusedCreditsLabel.Visible = False
                WithCredits = False
                CreditsBF = 0.0
            End If

        Else

            Me.UnusedCreditsTextBox.Visible = False
            Me.UnusedCreditsLabel.Visible = False
            WithCredits = False
            CreditsBF = 0.0
        End If

    End Sub

    Private Sub MarkAllCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MarkAllCheckBox.CheckedChanged

        If Me.MarkAllCheckBox.Checked = True Then
            Me.UnmarkAllCheckBox.Checked = False
        End If

        Select Case _TransType
            Case 3 'Bill Payment
                If Me.DialogJournalPayBillDataGridView.RowCount = 0 Then
                    MainMDI.StatusLabel.Text = "No items to Apply!"
                    Me.MarkAllCheckBox.Checked = False
                Else

                    Dim rws As Integer = Me.DialogJournalPayBillDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws
                        Dim ApAmtDue As Double
                        ApAmtDue = Me.DialogJournalPayBillDataGridView(PayBillAmtDue, j).Value
                        Me.DialogJournalPayBillDataGridView(PayBillAppTo, j).Value = True
                        Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value = ApAmtDue
                        Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Style.BackColor = Color.WhiteSmoke

                        j += 1
                    Loop


                End If

            Case 5 'Receive Payment
                If Me.DialogJournalRecvPymtDataGridView.RowCount = 0 Then
                    MainMDI.StatusLabel.Text = "No items to Apply!"
                    Me.MarkAllCheckBox.Checked = False
                Else
                    If Me.MarkAllCheckBox.Checked = True Then

                        Dim rws As Integer = Me.DialogJournalRecvPymtDataGridView.RowCount
                        Dim j As Integer = 0
                        Do While j < rws
                            Dim ApAmtDue As Double
                            ApAmtDue = Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, j).Value
                            Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = True
                            Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = ApAmtDue
                            Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Style.BackColor = Color.WhiteSmoke

                            j += 1
                        Loop
                        'Me.UnmarkAllCheckBox.Checked = False
                    End If

                End If

            Case 22 'Make Refund
                If Me.MakeRefundDataGridView.RowCount = 0 Then
                    MainMDI.StatusLabel.Text = "No items to Apply!"
                    Me.MarkAllCheckBox.Checked = False
                Else

                    Dim rws As Integer = Me.MakeRefundDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws
                        Dim ApAmtDue As Double
                        ApAmtDue = Me.MakeRefundDataGridView(MakeRefAmtDue, j).Value
                        Me.MakeRefundDataGridView(MakeRefAppTo, j).Value = True
                        Me.MakeRefundDataGridView(MakeRefPayment, j).Value = ApAmtDue
                        Me.MakeRefundDataGridView(MakeRefPayment, j).Style.BackColor = Color.WhiteSmoke

                        j += 1
                    Loop
                    'Me.UnmarkAllCheckBox.Checked = False
                End If
            Case 23 'Receive Refund
                If Me.ReceiveRefundDataGridView.RowCount = 0 Then
                    MainMDI.StatusLabel.Text = "No items to Apply!"
                    ' Me.MarkAllCheckBox.Checked = False
                Else

                    Dim rws As Integer = Me.ReceiveRefundDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws
                        Dim ApAmtDue As Double
                        ApAmtDue = Me.ReceiveRefundDataGridView(RcvRefAmtDue, j).Value
                        Me.ReceiveRefundDataGridView(RcvRefAppTo, j).Value = True
                        Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value = ApAmtDue
                        Me.ReceiveRefundDataGridView(RcvRefPayment, j).Style.BackColor = Color.WhiteSmoke

                        j += 1
                    Loop
                    ' Me.UnmarkAllCheckBox.Checked = False
                End If
        End Select

        Call GetTotalPayments()

    End Sub

    Private Sub UnmarkCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UnmarkAllCheckBox.CheckedChanged

        If Me.UnmarkAllCheckBox.Checked = True Then
            Me.MarkAllCheckBox.Checked = False
        End If

        Select Case _TransType

            Case 3 'Bill Payment
                If Me.DialogJournalPayBillDataGridView.RowCount = 0 Then
                    MainMDI.StatusLabel.Text = "No items to Apply!"
                    Me.UnmarkAllCheckBox.Checked = False
                Else

                    Dim rws As Integer = Me.DialogJournalPayBillDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws
                        Dim ApAmtDue As Double
                        ApAmtDue = Me.DialogJournalPayBillDataGridView(PayBillAmtDue, j).Value
                        Me.DialogJournalPayBillDataGridView(PayBillAppTo, j).Value = False
                        Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value = 0
                        Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Style.BackColor = Color.Silver

                        j += 1
                    Loop
                End If

            Case 5 'Receive Payment
                If Me.DialogJournalRecvPymtDataGridView.RowCount = 0 Then
                    MainMDI.StatusLabel.Text = "No items to Apply!"
                    Me.UnmarkAllCheckBox.Checked = False
                Else

                    Dim rws As Integer = Me.DialogJournalRecvPymtDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws
                        Dim ApAmtDue As Double
                        ApAmtDue = Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, j).Value
                        Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = False
                        Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = 0
                        Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Style.BackColor = Color.Silver

                        j += 1
                    Loop
                    '   Me.MarkAllCheckBox.Checked = False
                End If

            Case 22 'Make Refund
                If Me.MakeRefundDataGridView.RowCount = 0 Then
                    MainMDI.StatusLabel.Text = "No items to Apply!"
                    Me.UnmarkAllCheckBox.Checked = False
                Else

                    Dim rws As Integer = Me.MakeRefundDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws
                        Dim ApAmtDue As Double
                        ApAmtDue = Me.MakeRefundDataGridView(MakeRefAmtDue, j).Value
                        Me.MakeRefundDataGridView(MakeRefAppTo, j).Value = False
                        Me.MakeRefundDataGridView(MakeRefPayment, j).Value = 0
                        Me.MakeRefundDataGridView(MakeRefPayment, j).Style.BackColor = Color.Silver

                        j += 1
                    Loop
                    'Me.MarkAllCheckBox.Checked = False
                End If

            Case 23 'Receive Refund
                If Me.ReceiveRefundDataGridView.RowCount = 0 Then
                    MainMDI.StatusLabel.Text = "No items to Apply!"
                    Me.UnmarkAllCheckBox.Checked = False
                Else

                    Dim rws As Integer = Me.ReceiveRefundDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws
                        Dim ApAmtDue As Double
                        ApAmtDue = Me.ReceiveRefundDataGridView(RcvRefAmtDue, j).Value
                        Me.ReceiveRefundDataGridView(RcvRefAppTo, j).Value = False
                        Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value = 0
                        Me.ReceiveRefundDataGridView(RcvRefPayment, j).Style.BackColor = Color.Silver

                        j += 1
                    Loop
                    'Me.MarkAllCheckBox.Checked = False
                End If

        End Select

        Call GetTotalPayments()

    End Sub

    Private Sub GetTotalPayments()

        Dim TotalPays As Double = 0.0
        Dim TotalAmDues As Double = 0.0
        Dim UnpaidAmDues As Double = 0.0
        Dim TCredits As Double = 0.0
        If TotalAmtTextBox.Text = "" Then
            TotalAmtTextBox.Text = 0
        End If

        TCredits = CreditsBF + CDec(TotalAmtTextBox.Text)

        Select Case _TransType

            Case 3 'Bill Payment
                If Me.DialogJournalPayBillDataGridView.RowCount = 0 Then

                Else

                    Dim rws As Integer = Me.DialogJournalPayBillDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws

                        If Me.DialogJournalPayBillDataGridView(PayBillAppTo, j).Value = True Then

                            Dim pays As Double = 0.0
                            Dim amDues As Double = 0.0

                            'Apply Credits
                            pays = Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value
                            amDues = Me.DialogJournalPayBillDataGridView(PayBillAmtDue, j).Value


                            If TCredits > 0 Then
                                If amDues < TCredits Then
                                    Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value = amDues
                                    TCredits -= amDues
                                Else
                                    Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value = TCredits
                                    TCredits = 0
                                End If

                            Else
                                Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value = 0
                                Me.DialogJournalPayBillDataGridView(PayBillAppTo, j).Value = False
                            End If
                        End If

                        TotalPays += Me.DialogJournalPayBillDataGridView(PayBillPayment, j).Value
                        TotalAmDues += Me.DialogJournalPayBillDataGridView(PayBillAmtDue, j).Value

                        j += 1
                    Loop

                End If


                'Take Care of the Inkind
                'If Inkind then No Unused Credits

                Me.TotalAmtDueTextBox.Text = TotalAmDues - TotalPays
                FormatMe(Me.TotalAmtDueTextBox)

                If FrmShown Then
                    Dim myAccID As Integer = GetCurrentAccountID()
                    If myAccID = 53 Or myAccID = 54 Then TCredits = 0
                End If


                Me.NewCreditsTextBox.Text = TCredits
                FormatMe(Me.NewCreditsTextBox)


            Case 5 'Receive Payment
                If Me.DialogJournalRecvPymtDataGridView.RowCount = 0 Then

                Else

                    Dim rws As Integer = Me.DialogJournalRecvPymtDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws

                        'MsgBox(Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value)
                        If Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = True Then
                            Dim pays As Double = 0.0
                            Dim amDues As Double = 0.0


                            'Apply Credits
                            pays = Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value
                            amDues = Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, j).Value


                            If TCredits > 0 Then
                                If amDues < TCredits Then
                                    Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = amDues
                                    TCredits -= amDues
                                Else
                                    Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = TCredits
                                    TCredits = 0
                                End If
                            Else
                                Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value = 0
                                Me.DialogJournalRecvPymtDataGridView(RcvPymtAppTo, j).Value = False
                            End If

                        End If

                        TotalPays += Me.DialogJournalRecvPymtDataGridView(RcvPymtPayment, j).Value
                        TotalAmDues += Me.DialogJournalRecvPymtDataGridView(RcvPymtAmtDue, j).Value
                        j += 1
                    Loop
                    '   Me.MarkAllCheckBox.Checked = False
                End If

                Me.TotalAmtDueTextBox.Text = TotalAmDues - TotalPays
                FormatMe(Me.TotalAmtDueTextBox)

                If FrmShown Then
                    Dim myAccID As Integer = GetCurrentAccountID()
                    If myAccID = 53 Or myAccID = 54 Then TCredits = 0.0
                End If


                Me.NewCreditsTextBox.Text = TCredits
                FormatMe(Me.NewCreditsTextBox)

            Case 22 'Make Refund
                If Me.MakeRefundDataGridView.RowCount = 0 Then

                Else

                    Dim rws As Integer = Me.MakeRefundDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws

                        If Me.MakeRefundDataGridView(MakeRefAppTo, j).Value = True Then
                            Dim pays As Double = 0.0
                            Dim amDues As Double = 0.0
                            pays = Me.MakeRefundDataGridView(MakeRefPayment, j).Value
                            amDues = Me.MakeRefundDataGridView(MakeRefAmtDue, j).Value
                            If pays > amDues Then
                                Me.MakeRefundDataGridView(MakeRefPayment, j).Value = amDues
                            End If
                            TotalPays += Me.MakeRefundDataGridView(MakeRefPayment, j).Value
                            TotalAmDues += Me.MakeRefundDataGridView(MakeRefAmtDue, j).Value
                        End If

                        j += 1
                    Loop
                    'Me.MarkAllCheckBox.Checked = False
                End If

                Me.TotalAmtDueTextBox.Text = TotalAmDues - TotalPays
                FormatMe(Me.TotalAmtDueTextBox)

                Me.TotalAmtTextBox.Text = TotalPays
                FormatMe(Me.TotalAmtTextBox)

            Case 23 'Receive Refund
                If Me.ReceiveRefundDataGridView.RowCount = 0 Then

                Else

                    Dim rws As Integer = Me.ReceiveRefundDataGridView.RowCount
                    Dim j As Integer = 0
                    Do While j < rws

                        If Me.ReceiveRefundDataGridView(RcvRefAppTo, j).Value = True Then
                            Dim pays As Double = 0.0
                            Dim amDues As Double = 0.0
                            pays = Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value
                            amDues = Me.ReceiveRefundDataGridView(RcvRefAmtDue, j).Value
                            If pays > amDues Then
                                Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value = amDues
                            End If
                            TotalPays += Me.ReceiveRefundDataGridView(RcvRefPayment, j).Value
                            TotalAmDues += Me.ReceiveRefundDataGridView(RcvRefAmtDue, j).Value
                        End If

                        j += 1
                    Loop
                    'Me.MarkAllCheckBox.Checked = False
                End If

                Me.TotalAmtDueTextBox.Text = TotalAmDues - TotalPays
                FormatMe(Me.TotalAmtDueTextBox)

                Me.TotalAmtTextBox.Text = TotalPays
                FormatMe(Me.TotalAmtTextBox)

        End Select

    End Sub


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

    Private Sub SearchItemToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchItemToolStripMenuItem.Click

        Try
            ' Me.DialogJournalBSDataGridView.EditMode = DataGridViewEditMode.
            ' Dim r = Me.DialogJournalBSDataGridItemCode.DisplayIndex
            'Me.DialogJournalBSDataGridView.CurrentRow.Cells(r).Value = ""

            Dim frm As New AdvanceItemSearch
            frm.TransTypeID = _TransType

            frm.ShowDialog()
            frm = Nothing
            Dim MyItemID As Integer = SrchItmID

            If Not SrchComplete Then Exit Sub

            Dim ItmCodeIndex As Integer = Me.JournalBSDataGridItemCode.DisplayIndex
            Dim ItmQuanIndex As Integer = Me.DialogJournalBSDataGridQuan.DisplayIndex
            Dim ItmIDIndex As Integer = Me.DialogJournalBSDataGridItemID.DisplayIndex
            Dim RateIndex As Integer = Me.DialogJournalBSDataGridRate.DisplayIndex
            Dim DescIndex As Integer = Me.DialogJournalBSDataGridDescription.DisplayIndex


            Dim currRowIndx As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Index

            If Me.DialogJournalBSDataGridView.CurrentRow.IsNewRow Then
                If Me.DialogJournalBSDataGridView.AllowUserToAddRows = False Then Me.DialogJournalBSDataGridView.AllowUserToAddRows = True
                '   Me.DialogJournalBSDataGridView.Rows.Add()
                currRowIndx = Me.DialogJournalBSDataGridView.NewRowIndex - 1
            End If

            DialogJournalBSDataGridView.BeginEdit(True)

            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmIDIndex).Value = SrchItmID



            Me.DialogJournalBSDataGridView.Focus()
            '   Call SearchItemCode(, True)
            If DialogJournalBSDataGridView.IsCurrentCellDirty Then
                DialogJournalBSDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
            End If

            'Get the Item Price

            If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value Is DBNull.Value Then
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 1
            End If

            If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value Is Nothing Then
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 1
            End If

            If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 0 Then
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 1
            End If


            '  Me.DialogJournalBSDataGridView(ItmCodeIndex, currRowIndx).Value = SrchItmCod

            ' Dim MyID As Integer = Me.DialogJournalBSDataGridView(ItmIDIndex, currRowIndx).Value

            Dim MyID As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Cells(ItmIDIndex).Value
            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim myStr As String = "SELECT * FROM Items WHERE ItemID = " & MyID
            rows.CommandText = myStr
            rows.Connection = con
            dr = rows.ExecuteReader()
            Dim ItmTypID As Integer = 0
            Dim Cost As Double = 0.0
            Dim SalePrice As Double = 0.0
            Dim PurchaseDesc As String = ""
            Dim SaleDesc As String = ""

            Do While dr.Read()
                If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
                If Not dr("Cost") Is DBNull.Value Then Cost = dr("Cost")
                If Not dr("SalePrice") Is DBNull.Value Then SalePrice = dr("SalePrice")
                If Not dr("SalesDesc") Is DBNull.Value Then SaleDesc = dr("SalesDesc")
                If Not dr("PurchaseDesc") Is DBNull.Value Then PurchaseDesc = dr("PurchaseDesc")
                Exit Do
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            If con.State = ConnectionState.Open Then con.Close()

            Select Case ItmTypID

            End Select

            If _TableID = 1 Then 'Customer
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = SalePrice
                If ItmTypID <> 6 Then Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.DialogJournalBSDataGridDescription.DisplayIndex).Value = SaleDesc
            Else
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = Cost
                Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.DialogJournalBSDataGridDescription.DisplayIndex).Value = PurchaseDesc
            End If

            DialogJournalBSDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)

            ' ============ ADD NEW ROW - NO PLACEHOLDER ============
            Dim bs As BindingSource = TryCast(Me.DialogJournalBSDataGridView.DataSource, BindingSource)
            If bs IsNot Nothing Then
                ' Commit any pending edit
                Me.DialogJournalBSDataGridView.EndEdit()

                ' TEMPORARILY disable the placeholder row
                Me.DialogJournalBSDataGridView.AllowUserToAddRows = False

                ' Add new row to the data source
                bs.AddNew()

                ' Set some defaults for the new row
                Dim currentRow As DataRowView = TryCast(bs.Current, DataRowView)
                If currentRow IsNot Nothing Then
                    If _TransType <> 11 And _TransType <> 12 Then
                        currentRow("JournalID") = _journalID
                    End If
                    currentRow("ActivityID") = 1
                    currentRow("LastUpdated") = DateTime.Now
                End If

                ' Position to the new row (now it's the last row since no placeholder)
                bs.Position = bs.Count - 1

                ' Force UI refresh
                Me.DialogJournalBSDataGridView.Refresh()

                ' Position grid selection (last row since no placeholder)
                If Me.DialogJournalBSDataGridView.RowCount > 0 Then
                    Dim targetRowIndex As Integer = Me.DialogJournalBSDataGridView.RowCount - 1
                    Me.DialogJournalBSDataGridView.CurrentCell = Me.DialogJournalBSDataGridView.Rows(targetRowIndex).Cells(ItmIDIndex)
                    Me.DialogJournalBSDataGridView.BeginEdit(True)
                End If

                ' OPTIONAL: Re-enable if you want users to add more rows manually
                ' Me.DialogJournalBSDataGridView.AllowUserToAddRows = True
            End If



            If BSVisible = 1 Then

                If _TransType <> 5 And _TransType <> 3 And _TransType <> 10 _
            And _TransType <> 16 And _TransType <> 17 And _TransType <> 22 And _TransType <> 23 Then
                    'Call procedures
                    If _journalID = 0 Then
                        ' Call ItemDescription()
                    Else
                        ' Call ItemEditDescription()
                    End If

                    'call Procedure to check the sock
                    Call StockCheck()

                    Call ExpCalculate()
                    Call ItemCalculate()
                    Call BSTotal()
                    Call PLTotal()

                    TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                    Me.TotalAmtTextBox.Text = TotalAmt

                    TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
                    Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

                    Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                    Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                    FormatMe(Me.TotalAmtTextBox)
                    Call FormatItemsTab(ItmsTab)
                    Call FormatExpTab(ExpTab)

                    MainMDI.StatusLabel.ForeColor = Color.Black
                    MainMDI.StatusLabel.Text = "Ready"

                End If

            End If


            Call GroupItems()
        
        Catch ex As Exception
            MessageBox.Show("Alert! " & ex.Message)
        End Try

    End Sub

    Private Sub InKindCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InKindCheckBox.CheckedChanged

        Me.InKindTabControl.Visible = Me.InKindCheckBox.Checked
        'Me.DialogJournalBSDataGridTaxID.Visible = False
        'Me.DialogJournalBSDataGridTaxAmt.Visible = False
        'Me.DialogJournalBSDataGridAmount.Visible = False
        'Me.DialogJournalPLDataGridTaxID.Visible = False
        'Me.DialogJournalPLDataGridTaxAmt.Visible = False
        Call PymntMethod()

        If FrmShown And Not FrmClosing Then

            If _TransType = 6 Then

                If Me.InKindCheckBox.Checked Then
                    Me.DialogJournalBillRecdCheckBox.Checked = False
                    Me.DialogJournalBillRecdLabel.Visible = False
                    Me.DialogJournalBillRecdCheckBox.Visible = False
                    ReceiveItmsfromPO = False
                    Me.InvSalesNoLabel.Visible = False
                    Me.InvSaleNoComboBox.Visible = False
                Else
                    Me.DialogJournalBillRecdLabel.Visible = True
                    Me.DialogJournalBillRecdCheckBox.Visible = True
                End If

            ElseIf _TransType = 5 Or _TransType = 3 Then

                If Me.InKindCheckBox.Checked Then

                    If _TransType = 5 Then
                        Me.InKindReceiveSplitContainer.SplitterDistance = Me.DialogJournalTabControl.Height / 2
                        Me.InKindItemsTab.Controls.Add(Me.DialogJournalBSDataGridView)
                        Me.InKindServicesTab.Controls.Add(Me.DialogJournalPLDataGridView)
                        Me.InKindReceiveSplitContainer.Panel2Collapsed = False
                        Me.InKindReceiveSplitContainer.Panel1Collapsed = False

                        Me.JounalLabel.Text = "In Kind Receipt /Sponsors/CDF"

                    End If

                    If _TransType = 3 Then
                        Me.InKindTabControl.TabPages.Remove(Me.InKindServicesTab)
                        Me.InKindPayBillSplitContainer.Panel1.Controls.Add(Me.InKindTabControl)
                        Me.InKindItemsTab.Controls.Add(Me.DialogJournalBSDataGridView)
                        Me.InKindPayBillSplitContainer.SplitterDistance = Me.DialogJournalTabControl.Height / 2
                        Me.JounalLabel.Text = "In Kind Payment"
                        Me.InKindPayBillSplitContainer.Panel2Collapsed = False

                    End If


                    Me.GroupWithUndepositedRadioButton.Visible = False
                    Me.DepositedToRadioButton.Visible = False
                    Me.DepositedToComboBox.Visible = False
                    Me.DepositedToEditButton.Visible = False
                    Me.DialogJournalDepositedToLabel.Visible = False
                    Me.TotalAmtTextBox.Enabled = False
                    'Call procedures
                    Call ExpCalculate()
                    Call ItemCalculate()
                    Call BSTotal()
                    Call PLTotal()

                    TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                    Me.TotalAmtTextBox.Text = TotalAmt

                    Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                    Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                    FormatMe(Me.TotalAmtTextBox)
                    Call FormatItemsTab(ItmsTab)
                    Call FormatExpTab(ExpTab)

                Else

                    If _TransType = 5 Then
                        Me.GroupWithUndepositedRadioButton.Visible = True
                        Me.InKindReceiveSplitContainer.SplitterDistance = 0
                        Me.DepositedToRadioButton.Visible = True
                        Me.DialogJournalDepositedToLabel.Visible = False
                        Me.JounalLabel.Text = "Receipt on Account"
                        Me.InKindReceiveSplitContainer.Panel2.Controls.Add(Me.DialogJournalRecvPymtDataGridView)
                        Me.InKindReceiveSplitContainer.Panel2Collapsed = True

                        'Reset the Paid 
                        Me.DialogRecvPymtBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And TransTypeID = 1 And AmtDue > 0 And Paid = False And TableID = 1 And NameID = " & 0)

                        'Dim i As Integer = 0
                        'Dim mr As Integer = Me.DialogJournalBSDataGridView.RowCount - 1
                        'If mr > 0 Then
                        '    Me.DialogJournalBSBindingsource.Filter = "ItemID = 0"
                        'End If

                    End If

                    If _TransType = 3 Then
                        Me.DialogJournalDepositedToLabel.Visible = True
                        Me.InKindPayBillSplitContainer.SplitterDistance = 0
                        Me.InKindPayBillSplitContainer.Dock = DockStyle.Fill
                        Me.JounalLabel.Text = "Pay Bill"
                        Me.InKindPayBillSplitContainer.Panel2Collapsed = True

                        'Reset the payments grid
                        Me.DialogPayBillBindingSource.DataSource = myGetData("SELECT * FROM Journal WHERE Active = True And TransTypeID = 4 And Paid = False And AmtDue > 0 And TableID = 2 And NameID =" & 0.ToString())

                    End If


                    Me.TotalAmtTextBox.Enabled = False
                    'Call procedures
                    Call ExpCalculate()
                    Call ItemCalculate()
                    Call BSTotal()
                    Call PLTotal()

                    TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
                    Me.TotalAmtTextBox.Text = TotalAmt

                    Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
                    Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

                    FormatMe(Me.TotalAmtTextBox)
                    Call FormatItemsTab(ItmsTab)
                    Call FormatExpTab(ExpTab)

                    If _TransType = 3 Or _TransType = 5 Then
                        Me.DepositedToComboBox.Visible = True
                        Me.DepositedToEditButton.Visible = True
                        Me.TotalAmtTextBox.Enabled = True
                    End If




                End If

                Call LoadAccountsList()


                'NOW LOAD EVERYONE

            End If


        End If

    End Sub

    Private Sub UncheckControls()

        If _TransType = 5 Then
            Me.GroupWithUndepositedRadioButton.Visible = True
            Me.InKindReceiveSplitContainer.SplitterDistance = 2000
            Me.DepositedToRadioButton.Visible = True
            Me.DialogJournalDepositedToLabel.Visible = False
            Me.JounalLabel.Text = "Receipt on Account"

            Me.InKindReceiveSplitContainer.Dock = DockStyle.Fill
            Me.InKindReceiveSplitContainer.Panel1.Controls.Add(Me.InKindTabControl)
            Me.InKindReceiveSplitContainer.Panel1.Controls.Add(Me.DialogJournalRecvPymtDataGridView)
            Me.InKindReceiveSplitContainer.SplitterDistance = 5000

            Me.InKindItemsTab.Controls.Add(Me.DialogJournalBSDataGridView)
            Me.InKindServicesTab.Controls.Add(Me.DialogJournalPLDataGridView)

        End If

        If _TransType = 3 Then
            Me.InKindPayBillSplitContainer.Panel1.Controls.Add(Me.InKindTabControl)
            Me.DialogJournalDepositedToLabel.Visible = True
            Me.InKindPayBillSplitContainer.Dock = DockStyle.Fill
            Me.JounalLabel.Text = "Pay Bill"
            Me.DialogJournalPayBillDataGridView.Visible = True
            Me.InKindTabControl.TabPages.Remove(Me.InKindServicesTab)
            Me.InKindPayBillSplitContainer.Panel1.Controls.Add(Me.DialogJournalPayBillDataGridView)
            Me.InKindPayBillSplitContainer.SplitterDistance = 5000
            Me.DialogJournalCustomerSupplierLabel.Text = "Supplier:"
            Me.SupplierIDComboBox.Text = "-Select Supplier-"
        End If


        '   Me.TotalAmtTextBox.Enabled = False
        'Call procedures
        Call ExpCalculate()
        Call ItemCalculate()
        Call BSTotal()
        Call PLTotal()

        TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
        Me.TotalAmtTextBox.Text = TotalAmt

        Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
        Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

        FormatMe(Me.TotalAmtTextBox)
        Call FormatItemsTab(ItmsTab)
        Call FormatExpTab(ExpTab)

        If _TransType = 3 Or _TransType = 5 Then
            Me.DepositedToComboBox.Visible = True
            Me.DepositedToEditButton.Visible = True
            Me.TotalAmtTextBox.Enabled = True
        End If

    End Sub
    Private Sub SearchOrderToolStripComboBox_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchOrderToolStripComboBox.Click

    End Sub

    Private Sub SearchOrderToolStripComboBox_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SearchOrderToolStripComboBox.SelectedIndexChanged

        Dim i As Integer = SearchOrderToolStripComboBox.SelectedIndex
        Call LoadCustomerList(i)

        'Select Case i

        '    Case 0 'Reg No

        '    Case 1 'Sirname

        '    Case 2 'Firstname

        '    Case 3 'Middlename

        'End Select

    End Sub



    Private Sub SearchButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchButton.Click

        Dim tOwnerID As Integer = GetFieldVal("TransType", "TransOwnerID", "TransTypeID = " & _TransType)

        Dim frm As New SearchName
        Dim result As DialogResult

        Select Case tOwnerID
            Case 2 'Customer
                frm._table = "Customer"
                frm._fields = {"CustomerID", "RefNo", "FirstName", "MiddleName", "Surname", "Tel", "CustomerDetails"}
                frm._criteria = "CustomerDetails"
            Case 3 'Supplier
                frm._table = "Employee"
                frm._fields = {"EmployeeID", "EmpNo", "FirstName", "MiddleName", "Surname", "Tel", "Town"}
                frm._filter1 = "isSupplier = True"
                frm._criteria = "FirstName"

            Case 4 'Employee
                frm._table = "Employee"
                frm._fields = {"EmployeeID", "EmpNo", "FirstName", "MiddleName", "Surname", "Tel", "Town"}
                frm._filter1 = "isEmployee = True"
            Case 5 'PAYE
                frm._table = "Employee"
                frm._fields = {"EmployeeID", "EmpNo", "FirstName", "MiddleName", "Surname", "Tel", "Town"}
                frm._filter1 = "isPAYE = True"
        End Select

        result = frm.ShowDialog
        Dim SearchID As Integer = frm._myID

        'GetTenantID
        '   Dim StenantID As Integer = GetMemberID(SearchID)

        If SearchID > 0 Then
            Select Case tOwnerID
                Case 2 'Customer
                    _Customer = SearchID
                    'f.FillCombo(Me.CustomerIDComboBox, "Customer", "CustomerID", SearchID, "RefNo, FirstName,MiddleName,Surname")
                    Call LoadCustomerList(SearchID)
                Case 3 'Supplier
                    _Supplier = SearchID
                    Call LoadSupplierList()
                Case 4
                Case 5
            End Select
        End If

    End Sub

    Private Sub DialogJournalMemoTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogJournalMemoTextBox.TextChanged
        '   Me.DialogJournalMemoTextBox.Text = Me.DialogJournalCustMsgTextBox.Text
        Me.DialogJournalCustMsgTextBox.Text = Me.DialogJournalMemoTextBox.Text

    End Sub

    Private filePaths As New List(Of String) ' To store file paths
    ' Method to browse and save file
    Public Sub BrowseAndSaveFile(ByVal journalID As Integer)

        Using openFileDialog As New OpenFileDialog()
            openFileDialog.Title = "Select a File to Upload"
            openFileDialog.Filter = "All Files|*.*" ' Customize filter if needed
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                Dim selectedFilePath As String = openFileDialog.FileName
                '  SaveFileToDatabase(selectedFilePath, journalID)
            Else
                MessageBox.Show("No file selected.")
            End If
        End Using
    End Sub

    Private Sub PreviewFile(ByVal filePath As String)
        If IsImageFile(filePath) Then
            ' If the file is an image, display it in the PictureBox
            FilePictureBox.Image = Image.FromFile(filePath)
        ElseIf IsPdfFile(filePath) Then
            ' If the file is a PDF, open it with the default viewer
            Process.Start(filePath)
            MessageBox.Show("PDF opened in default viewer.", "Preview", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            ' For other file types, open them with the default associated application
            Process.Start(filePath)
            MessageBox.Show("File opened in default viewer.", "Preview", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub AddFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddFileButton.Click

        Using openFileDialog As New OpenFileDialog()
            openFileDialog.Title = "Select Files to Upload"
            openFileDialog.Filter = "All Files|*.*"
            openFileDialog.Multiselect = True ' Allow multiple file selection

            If openFileDialog.ShowDialog() = DialogResult.OK Then
                ' Add selected files to the FileListBox and fileBuffer
                For Each filePath As String In openFileDialog.FileNames
                    ' Read file data into a byte array
                    Dim fileData As Byte() = File.ReadAllBytes(filePath)

                    ' Get the file name (without path)
                    Dim fileName As String = Path.GetFileName(filePath)

                    ' Add the file name and data to the fileBuffer dictionary
                    If Not fileBuffer.ContainsKey(fileName) Then
                        fileBuffer(fileName) = fileData
                        FileListBox.Items.Add(fileName) ' Add the file name to the ListBox
                    Else
                        MessageBox.Show("File '{fileName}' is already attached.", "Duplicate File", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Next

                MessageBox.Show("Files added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("No files selected.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
        MainMDI.StatusStrip.Text = "Ready"

        ' Other commented-out code remains unchanged
        MainMDI.StatusStrip.Text = "Ready"
    End Sub
    Private stopped As Boolean = False
    Private direction As String = "Forward"
    Dim JournalTable As DataTable = Nothing

    Dim fileTypes As New Dictionary(Of String, String)()
    Private fileBuffer As New Dictionary(Of String, Byte())


    Private Sub SaveToOB(ByVal isMyJournalsID As Integer)



        Try
            ' Ensure there are files to save
            If fileBuffer.Count = 0 Then
                MessageBox.Show("No files to save!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Establish a connection to the MS Access database
            Using conn As New OleDbConnection(GetConString())
                conn.Open()

                ' Loop through each key-value pair in the fileBuffer dictionary
                For Each kvp As KeyValuePair(Of String, Byte()) In fileBuffer
                    Dim fileName As String = kvp.Key ' File name stored in the dictionary
                    Dim fileData As Byte() = kvp.Value ' Binary content of the file
                    Dim fileType As String = Path.GetExtension(fileName) ' Get file extension

                    ' Define SQL query to insert the file details
                    Dim query As String = "INSERT INTO Documents (JournalID, FileContent, FileName, FileType) " &
                                          "VALUES (@JournalID, @FileContent, @FileName, @FileType)"

                    Using cmd As New OleDbCommand(query, conn)
                        ' Add parameters
                        cmd.Parameters.AddWithValue("@JournalID", isMyJournalsID) ' Replace with actual JournalID
                        cmd.Parameters.AddWithValue("@FileContent", fileData)
                        cmd.Parameters.AddWithValue("@FileName", fileName)
                        cmd.Parameters.AddWithValue("@FileType", fileType)

                        ' Execute the query
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                MessageBox.Show("Files saved successfully to the database.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error saving files to the database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub StopPlay()

        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopped
        ' Me.StopButton.Enabled = False
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.play
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplay
        stopped = True

    End Sub

    Private Sub DelFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelFileButton.Click

        Call StopPlay()
        Dim result As DialogResult =
MessageBox.Show("Are you sure you want to delete the selected file(s)?  ", "Delete file(s)",
MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = Windows.Forms.DialogResult.Yes Then
            'For Each file As String In Me.FileListBox.SelectedItems
            Call RemoveFile(Me.FileListBox.SelectedItem)

        End If
    End Sub
    Private docFolder As String = AppPath & "\JournalDocs\"

    Private Sub RemoveFile(ByVal file As String)

        'Confirm whether the directory is valid
        Dim filePos As Integer = Me.FileListBox.SelectedIndex
        Dim splitter As String = String.Empty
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

    Private Sub ViewFileBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewFileBtn.Click

    End Sub

    Private Sub EditAttachButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditAttachButton.Click

    End Sub

    Private Sub FileListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FileListBox.SelectedIndexChanged

    End Sub

    Private Sub OtherFamilyMembersDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles OtherFamilyMembersDataGridView.CellBeginEdit
        If Me.OtherFamilyMembersDataGridView.CurrentRow.IsNewRow Then
            Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(Me.dgvID.DisplayIndex).Value = 0
            Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(Me.dgvMemberID.DisplayIndex).Value = valCustomerID
        End If

    End Sub

    Private Sub OtherFamilyMembersDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles OtherFamilyMembersDataGridView.CellContentClick

    End Sub

    Private Sub OtherFamilyMembersDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles OtherFamilyMembersDataGridView.CellLeave
        Try

            If Me.OtherFamilyMembersDataGridView.IsCurrentCellInEditMode = True Then

                If OtherFamilyMembersDataGridView.IsCurrentCellDirty Then
                    OtherFamilyMembersDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                End If

                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"

                Dim IDIndx As Integer = Me.dgvID.DisplayIndex
                Dim OtherMemberIndx As Integer = Me.dgvOtherMemberID.DisplayIndex
                Dim OtherMemberNamIndx As Integer = Me.dgvMemberName.DisplayIndex

                If Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(IDIndx).Value Is DBNull.Value Then
                    Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(IDIndx).Value = 0
                End If
                If Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(IDIndx).Value Is Nothing Then
                    Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(IDIndx).Value = 0
                End If

                If Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value Is DBNull.Value Then
                    Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value = 0
                End If
                If Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value Is Nothing Then
                    Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value = 0
                End If

                Dim MyID As Integer = Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value

                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""

                If con.State = ConnectionState.Closed Then con.Open()
                Dim Rows As New OleDbCommand
                Dim dr As OleDbDataReader
                Dim Str As String = "SELECT * FROM Customer WHERE CustomerID = " & MyID

                Rows.CommandText = Str
                Rows.Connection = con
                dr = Rows.ExecuteReader()

                Do While dr.Read()
                    If Not dr("FirstName") Is DBNull.Value Then FNam = dr("FirstName")
                    If Not dr("MiddleName") Is DBNull.Value Then MNam = dr("MiddleName")
                    If Not dr("Surname") Is DBNull.Value Then SNam = dr("Surname")
                    Exit Do
                Loop

                Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberNamIndx).Value = FNam & " " & MNam & " " & SNam

                If con.State = ConnectionState.Open Then con.Close()

            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub OtherFamilyMembersDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles OtherFamilyMembersDataGridView.DataError

    End Sub

    Private Sub DialogJournalBSDataGridView_CellErrorTextChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalBSDataGridView.CellErrorTextChanged

    End Sub
End Class