Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports System.Data
Imports System.Data.OleDb
Imports System.Configuration

Public Class JournalListOLD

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

    Dim dJID As Integer
    Dim dActID As Integer
    Dim dClassID As Integer
    Dim dSuppilerID As Integer
    Dim dCustomerID As Integer
    Dim dDepositToID As Integer
    Dim dPymtMtdID As Integer
    Dim dPostedID As Integer
    Dim dNameID As Integer

    Dim ClientID As Integer

#Region "Journal"

    'Journal
    Dim jisNew As Boolean = True
    Dim jmyJID As Integer
    Dim jdtd As Date = Date.Today()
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
    Dim jtblName As String = "Customer"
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

    Dim TryPath As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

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

    Dim _TransTypej As Integer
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

        Dim i As Integer = 0
        Dim Rws As Integer = Me.JournalDataGridView.RowCount

        If con.State = ConnectionState.Closed Then con.Open() 'Open connection

        Do While i < Rws

            Dim myID As Integer = Me.JournalDataGridView(Me.dgridNameID.DisplayIndex, i).Value
            Dim TableID As Integer = Me.JournalDataGridView(Me.JournalDataGridTableID.DisplayIndex, i).Value
            Dim isTransTypeID As Integer = Me.JournalDataGridView(Me.JournalDataGridTransTypeID.DisplayIndex, i).Value

            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim Str As String = ""

            Dim sNam As String = ""
            Dim fNam As String = ""
            Dim mNam As String = ""
            Dim Nam As String = ""
            Dim isEmp As Boolean = False
            Dim isSup As Boolean = False
            Dim isPayee As Boolean = False

            If isTransTypeID = 3 Or isTransTypeID = 5 Then

                If Me.JournalDataGridView(Me.dgridisReverse.DisplayIndex, i).Value Then
                    Me.JournalDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.AliceBlue
                End If

            End If

            Select Case TableID

                Case 1 'Customer

                    Str = "SELECT * FROM Customer WHERE CustomerID = " & myID
                    rows.CommandText = Str
                    rows.Connection = con
                    dr = rows.ExecuteReader
                    Do While dr.Read()
                        If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
                        If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
                        If Not dr("MiddleName") Is DBNull.Value Then mNam = dr("MiddleName")
                        Exit Do
                    Loop
                    Nam = fNam & " " & mNam & " " & sNam

                Case 2 'Supplier

                    Str = "SELECT * FROM Employee WHERE EmployeeID = " & myID
                    rows.CommandText = Str
                    rows.Connection = con
                    dr = rows.ExecuteReader
                    Do While dr.Read()
                        If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
                        If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
                        If Not dr("MiddleName") Is DBNull.Value Then mNam = dr("MiddleName")

                        If Not dr("isEmployee") Is DBNull.Value Then isEmp = dr("isEmployee")
                        If Not dr("isSupplier") Is DBNull.Value Then isSup = dr("isSupplier")
                        If Not dr("isPayee") Is DBNull.Value Then isPayee = dr("isPayee")
                        Exit Do
                    Loop

                    If isEmp Then
                        Nam = fNam & " " & mNam & " " & sNam & " (Employee)"
                    ElseIf isSup Then
                        Nam = fNam & " " & mNam & " " & sNam & " (Supplier)"
                    ElseIf isPayee Then
                        Nam = sNam & " (Payee)"
                    End If

                Case 3 'Tenant

                Case 4 'LandLord

            End Select

            Me.JournalDataGridView(Me.dgridName.DisplayIndex, i).Value = Nam

            i += 1
        Loop

        If con.State = ConnectionState.Open Then con.Close() 'Close connection

    End Sub

    Private Sub GridStyles()

        JournalDataGridView.EnableHeadersVisualStyles = False
        JournalDataGridView.ColumnHeadersHeight = 40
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

    Private Sub JournalList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub JournalList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'MyDataSet.ItemGroup' table. You can move, or remove it, as needed.
        Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
        'TODO: This line of code loads data into the 'MyDataSet.Currency' table. You can move, or remove it, as needed.
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)

        Me.JournalBindingSource.Sort = "JournalID DESC, Dated DESC"

        dJID = Me.dgridJournalID.DisplayIndex
        dActID = Me.dgridAccountID.DisplayIndex
        dClassID = Me.JournalDataGridClassID.DisplayIndex
        dSuppilerID = Me.JournalDataGridProviderID.DisplayIndex
        dCustomerID = Me.JournalDataGridCustomerID.DisplayIndex
        dDepositToID = Me.dgridActDepositedTo.DisplayIndex
        dPymtMtdID = Me.JournalDataGridPymtMethodID.DisplayIndex
        dPostedID = Me.JournalDataGridPosted.DisplayIndex
        dNameID = Me.dgridNameID.DisplayIndex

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

        Call GridStyles()
    End Sub

    Private Sub JournalList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Call DgridColor()
        If Me.JournalDataGridView.RowCount = 0 Then Me.ReverseButton.Enabled = False
        Me.JournalDataGridView.Focus()

        Call Naming()


    End Sub

    Private Sub JournalList_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SizeChanged

        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Call DgridColor()
        Call Naming()

    End Sub


    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        _ClntID = 0
        _ActID = 0

        _TableID = Me._jTableID
        _TransType = Me._jTransType
        _JCrDrID = Me._jJCrDrID
        _JDCrDrID = Me._jJDCrDrID
        _Posting = Me._jPosting
        _ClosedFY = Me._jClosedFY
        Journ = Me.jJourn
        JournNoGen = Me.jJournNoGen

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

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

            'BillPosted = Me.JournalDataGridView.CurrentRow.Cells(dPostedID).Value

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

        End If

    End Sub

    Private Sub JournalDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles JournalDataGridView.CellContentClick


    End Sub

    Private Sub JournalDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles JournalDataGridView.CellDoubleClick

        Select Case _jTransType

            Case 3, 5, 22, 23
                'Not Editable
            Case Else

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

                    chPayeeID = Me.JournalDataGridView.CurrentRow.Cells(dNameID).Value
                    chPayeeTyp = Me.JournalDataGridView.CurrentRow.Cells(ClientID).Value

                    _TableID = Me._jTableID
                    _TransType = Me._jTransType
                    _JCrDrID = Me._jJCrDrID
                    _JDCrDrID = Me._jJDCrDrID
                    _Posting = Me._jPosting
                    _ClosedFY = Me._jClosedFY
                    Journ = Me.jJourn
                    JournNoGen = Me.jJournNoGen

                    Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
                    Call RefreshJournalList()

                End If
        End Select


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

        If Me.JournalDataGridView.CurrentRow.Cells(Me.dgridisReversed.DisplayIndex).Value Or Me.JournalDataGridView.CurrentRow.Cells(Me.dgridisReverse.DisplayIndex).Value Then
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
        ' MainMDI.MainStatusLabel.Text = "Data is missing in the list!"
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

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value

            Call DeleteJournal(MyID)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub ViewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewButton.Click

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else


            MainMDI.StatusLabel.Text = "Please wait ..."
            Me.Cursor = Cursors.WaitCursor

            rptMyID = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value

            Select Case _jTransType

                Case 1 'Invoice Customer


                    rptTitle = "Member/Client Invoice"
                    rptJournNo = "Invoice No:"

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Member/Client Invoice"
                    Call OpenChildForm(frmCustomerInvoice)

                Case 2 'Issue PO

                    rptTitle = "Purchase Order"
                    rptJournNo = "PO No:"

                    frmSupplierItemReceipt.Close()

                    ''call the form with the report
                    frmSupplierItemReceipt.Text = " Purchase Order"
                    Call OpenChildForm(frmSupplierItemReceipt)


                Case 3 'Make Payment

                    Dim frm As New MainMDI
                    frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                    Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & rptMyID).Length

                    If MyCount > 0 Then

                        frmSupplierPayment.Close()
                        Call OpenChildForm(frmSupplierPayment)

                    Else

                        frmSupplierAdvancePymt.Close()
                        Call OpenChildForm(frmSupplierAdvancePymt)

                    End If

                Case 4 'Receive Bill

                Case 5 'Recieve Payment

                    Dim frm As New MainMDI
                    frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                    Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & rptMyID).Length

                    If MyCount > 0 Then
                        frmCustomerPayment.Close()
                        Call OpenChildForm(frmCustomerPayment)
                    Else
                        frmCustomerAdvancePymt.Close()
                        Call OpenChildForm(frmCustomerAdvancePymt)
                    End If

                Case 6 'Receive Items

                    rptTitle = "Item Receipt"
                    rptJournNo = "Ref No:"

                    frmSupplierItemReceipt.Close()

                    ''call the form with the report
                    frmSupplierItemReceipt.Text = " Item Receipt"
                    Call OpenChildForm(frmSupplierItemReceipt)


                Case 7 'Receive Sales Order

                    rptTitle = "Member/Client Sales Order"
                    rptJournNo = "Ref No:"

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Member/Client Sales Order"
                    Call OpenChildForm(frmCustomerInvoice)

                Case 8 'Cash Sales

                    rptTitle = "Cash Receipt"
                    rptJournNo = "Ref No:"

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Cash Receipt"
                    Call OpenChildForm(frmCustomerInvoice)


                Case 9 'Bank Deposit


                Case 10 'Bank Transfer


                Case 11 'Issue Credit Memo

                    rptTitle = "Credit Memo"
                    rptJournNo = "Credit No:"

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Credit Memo"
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


                Case 15 'Direct Debit


                Case 16 'Capitalisation


                Case 17 'Amortisation


                Case 18 'Bank Charges


                Case 19 'Bank Interest


                Case 20 'Issue Quotation

                    rptTitle = "Member/Client Quotation"
                    rptJournNo = "Ref No:"

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Member/Client Quotation"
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

            End Select

            MainMDI.StatusLabel.Text = "Ready"
            Me.Cursor = Cursors.Default

        End If

    End Sub

    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintButton.Click

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
            Dim rptTitle As String
            Dim rptJournNo As String

            Call PrintSetting()

            If PrintSet = True Then 'print settings is True i.e OK

                MainMDI.StatusLabel.Text = "Printing ..."

                Me.Cursor = Cursors.WaitCursor

                Select Case _jTransType

                    Case 1 'Invoice Customer

                        rptTitle = "Member/Client Invoice"
                        rptJournNo = "Invoice No:"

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
                            Dim cryRpt As New crSupplierAdvancePymt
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
                        Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & rptMyID).Length

                        If MyCount > 0 Then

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


                        Else

                            'Instantiate the Report
                            Dim cryRpt As New crCustomerAdvancePymt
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

                        rptTitle = "Member/Client Sales Order"
                        rptJournNo = "Ref No:"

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

                    Case 8 'Cash Sales

                        'rptTitle = "Cash Receipt"
                        'rptJournNo = "Ref No:"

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

                    Case 9 'Bank Deposit


                    Case 10 'Bank Transfer


                    Case 11 'Issue Credit Memo

                        rptTitle = "Credit Memo"
                        rptJournNo = "Credit No:"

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


                    Case 15 'Direct Debit


                    Case 16 'Capitalisation


                    Case 17 'Amortisation


                    Case 18 'Bank Charges


                    Case 19 'Bank Interest


                    Case 20 'Issue Quotation

                        rptTitle = "Member/Client Quotation"
                        rptJournNo = "Ref No:"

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

            End If

        End If

    End Sub

    Private Sub ExportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExportButton.Click


        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.JournalDataGridView.CurrentRow.Cells(dJID).Value
            Dim rptTitle As String
            Dim rptJournNo As String

            Call SaveSettings()

            If SaveSet = True Then 'Save settings is True i.e OK

                MainMDI.StatusLabel.Text = "Exporting ..."
                Me.Cursor = Cursors.WaitCursor

                Select Case _jTransType

                    Case 1 'Invoice Customer

                        rptTitle = "Member/Client Invoice"
                        rptJournNo = "Invoice No:"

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
                        ' cryRpt.SetParameterValue("CompanyID", MyCompanyID)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Invoice.pdf")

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
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Payment Receipt.pdf")

                        Else

                            'Instantiate the Report
                            Dim cryRpt As New crSupplierAdvancePymt
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Payment Receipt.pdf")


                        End If

                    Case 4 'Receive Bill

                    Case 5 'Recieve Payment

                        Dim frm As New MainMDI
                        frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                        Dim MyCount As Integer = frm.MyDataSet.PaymentDetails.Select("JournalID =" & rptMyID).Length

                        If MyCount > 0 Then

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
                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Payment Receipt.pdf")

                        Else

                            'Instantiate the Report
                            Dim cryRpt As New crCustomerAdvancePymt
                            'Declare a variable of the type Dataset
                            Dim myDataset As DataSet
                            'Assign the declared Dataset to Reportform Dataset
                            myDataset = Me.MyDataSet
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(myDataset)
                            'Assign Parameters
                            cryRpt.SetParameterValue("JournalID", MyID)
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

                        rptTitle = "Member/Client Sales Order"
                        rptJournNo = "Ref No:"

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

                    Case 8 'Cash Sales

                        rptTitle = "Cash Receipt"
                        rptJournNo = "Ref No:"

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
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Cash Receipt.pdf")


                    Case 9 'Bank Deposit


                    Case 10 'Bank Transfer


                    Case 11 'Issue Credit Memo

                        rptTitle = "Credit Memo"
                        rptJournNo = "Credit No:"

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


                    Case 15 'Direct Debit


                    Case 16 'Capitalisation


                    Case 17 'Amortisation


                    Case 18 'Bank Charges


                    Case 19 'Bank Interest


                    Case 20 'Issue Quotation

                        rptTitle = "Member/Client Quotation"
                        rptJournNo = "Ref No:"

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
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Quotation.pdf")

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


                End Select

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


            Dim namID As Integer = 0

            JID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
            BankAcID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridActDepositedTo.DisplayIndex).Value
            ARAPID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridAccountID.DisplayIndex).Value
            TotalAmt = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridTotalAmt.DisplayIndex).Value
            JournalNo = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalNo.DisplayIndex).Value
            namID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridNameID.DisplayIndex).Value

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
                Dim Rows1 As New OleDbCommand("SELECT AmtDue, TotalAmt FROM Journal WHERE JournalID = " & InvBillID, con)
                dr1 = Rows1.ExecuteReader()

                Do While dr1.Read()

                    Dim AmtDue As Double = 0.0
                    Dim OriginalAmt As Double = 0.0
                    Dim NewAmtDue As Double = 0.0
                    Dim Refundable As Boolean = False
                    If Not dr1("TotalAmt") Is DBNull.Value Then OriginalAmt = dr1("TotalAmt")
                    If Not dr1("AmtDue") Is DBNull.Value Then AmtDue = dr1("AmtDue")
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

            'Create a Reverse of the Payment
            If _TransTypej = 5 Then

                jamt = TotalAmt
                jtAmt = jamt
                jtblID = 1
                jactID = ARAPID
                jjNo = "RP "
                jttpID = 5 'Payment
                jnameID = namID
                jcustID = namID
                jmemo = "Payment Reverse for (" & JournalNo & ")"
                jdesc = jmemo
                jcusMsg = jmemo
                jquan = 1
                jrate = jamt
                jamtdue = 0
                jpaid = False
                jrefund = False
                jExchRate = ExRate
                curr = FCurrencyID

                Call SaveJournal(jisNew, 0, jdtd, jjNo, jPONo, jchqNo, jttpID, jactID, jundepGp, jdepTo, jdepToID, 1, jtAmt, jsuppID, jcustID, jtenID, jlldID, jamtpd, jbal, jamtdue, Credits, CreditsBF, jpymt, jnameID, jtblID, jtblName, jclsID, jpymthID, jaddress, jmemo, jcusMsg, jbillRcd, jbilled, jcredit, jincVAT, jtoPrint, junDep, jdelvd, jpaid, jvoid, jrefund, jrefunded, jreconciled, jopening, jposted, jactive, jFYclose, jConvJID, jConv, jExchRate, jCurr, , True)

                jmyJID = GetMyTableNewID("JournalID", "Journal")

                jjNo = TransactionSerialGen(jmyJID, jttpID)
                jjBSID = 0
                jjPLID = 0

                'Dr. Account Receivable
                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, (jtAmt - Credits), jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                If CreditsToRvrs > 0 Then

                    'Dr. Account Receivable (Advance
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
                jactID = BankAcID 'Cash and Bank
                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)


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
                jExchRate = ExRate
                curr = FCurrencyID

                Call SaveJournal(jisNew, 0, jdtd, jjNo, jPONo, jchqNo, jttpID, jactID, jundepGp, jdepTo, jdepToID, 1, jtAmt, jsuppID, jcustID, jtenID, jlldID, jamtpd, jbal, jamtdue, Credits, CreditsBF, jpymt, jnameID, jtblID, jtblName, jclsID, jpymthID, jaddress, jmemo, jcusMsg, jbillRcd, jbilled, jcredit, jincVAT, jtoPrint, junDep, jdelvd, jpaid, jvoid, jrefund, jrefunded, jreconciled, jopening, jposted, jactive, jFYclose, jConvJID, jConv, jExchRate, jCurr, , True)

                jmyJID = GetMyTableNewID("JournalID", "Journal")

                jjNo = TransactionSerialGen(jmyJID, jttpID)
                jjBSID = 0
                jjPLID = 0

                'Dr. Account Receivable
                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                'Dr Bank
                jactID = BankAcID 'Cash and Bank
                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

            End If

            If con.State = ConnectionState.Open Then con.Close()
            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)


        End If

        Call DgridColor()

    End Sub

    Private Sub DgridColor()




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
End Class