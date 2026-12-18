

Imports System.Windows.Forms
Imports System.Data.SqlClient

Public Class SupplierManager

    Dim dPOID As Integer
    Dim dPOActID As Integer
    Dim dPOClassID As Integer
    Dim dPOSuppilerID As Integer
    Dim dPOCustomerID As Integer
    Dim dPODepositToID As Integer
    Dim dPOPymtMtdID As Integer

    Dim dBillID As Integer
    Dim dBillActID As Integer
    Dim dBillClassID As Integer
    Dim dBillSuppilerID As Integer
    Dim dBillCustomerID As Integer
    Dim dBillDepositToID As Integer
    Dim dBillPymtMtdID As Integer

    Dim dPymtID As Integer
    Dim dPymtActID As Integer
    Dim dPymtClassID As Integer
    Dim dPymtSuppilerID As Integer
    Dim dPymtCustomerID As Integer
    Dim dPymtDepositToID As Integer
    Dim dPymtPymtMtdID As Integer

    Dim dDrNoteID As Integer
    Dim dDrNoteActID As Integer
    Dim dDrNoteClassID As Integer
    Dim dDrNoteSuppilerID As Integer
    Dim dDrNoteCustomerID As Integer
    Dim dDrNoteDepositToID As Integer
    Dim dDrNotePymtMtdID As Integer


#Region "Form Load"

    Private Sub SupplierManager_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub SupplierManager_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Call GridAssignment()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.ItemTypesTableAdapter.Fill(Me.MyDataSet.ItemTypes)
        Me.ValuationMethodTableAdapter.Fill(Me.MyDataSet.ValuationMethod)
        Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
        Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)
        Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
        Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()


    End Sub

    Private Sub GridAssignment()

        Me.dPOID = Me.POJournalDataGridJournalID.DisplayIndex
        dPOActID = Me.POJournalDataGridAccountID.DisplayIndex
        dPOClassID = Me.POJournalDataGridClassID.DisplayIndex
        dPOSuppilerID = Me.POJournalDataGridProviderID.DisplayIndex
        dPOCustomerID = Me.POJournalDataGridCustomerID.DisplayIndex
        dPODepositToID = Me.POJournalDataGridActDepositedTo.DisplayIndex
        dPOPymtMtdID = Me.POJournalDataGridPymtMethodID.DisplayIndex

        Me.dBillID = Me.BillsJournalDataGridJournalID.DisplayIndex
        dBillActID = Me.BillsJournalDataGridAccountID.DisplayIndex
        dBillClassID = Me.BillsJournalDataGridClassID.DisplayIndex
        dBillSuppilerID = Me.BillsJournalDataGridProviderID.DisplayIndex
        dBillCustomerID = Me.BillsJournalDataGridCustomerID.DisplayIndex
        dBillDepositToID = Me.BillsJournalDataGridActDepositedTo.DisplayIndex
        dBillPymtMtdID = Me.BillsJournalDataGridPymtMethodID.DisplayIndex

        Me.dPymtID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dPymtActID = Me.PaymentsJournalDataGridAccountID.DisplayIndex
        dPymtClassID = Me.PaymentsJournalDataGridClassID.DisplayIndex
        dPymtSuppilerID = Me.PaymentsJournalDataGridProviderID.DisplayIndex
        dPymtCustomerID = Me.PaymentsJournalDataGridCustomerID.DisplayIndex
        dPymtDepositToID = Me.PaymentsJournalDataGridActDepositedTo.DisplayIndex
        dPymtPymtMtdID = Me.PaymentsJournalDataGridPymtMethodID.DisplayIndex

        Me.dDrNoteID = Me.DrNotesJournalDataGridJournalID.DisplayIndex
        dDrNoteActID = Me.DrNotesJournalDataGridAccountID.DisplayIndex
        dDrNoteClassID = Me.DrNotesJournalDataGridClassID.DisplayIndex
        dDrNoteSuppilerID = Me.DrNotesJournalDataGridProviderID.DisplayIndex
        dDrNoteCustomerID = Me.DrNotesJournalDataGridCustomerID.DisplayIndex
        dDrNoteDepositToID = Me.DrNotesJournalDataGridActDepositedTo.DisplayIndex
        dDrNotePymtMtdID = Me.DrNotesJournalDataGridPymtMethodID.DisplayIndex

    End Sub

#End Region

#Region "PO"

    Private Sub NewPOButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewPOButton.Click

        _ActID = Me.AccountIDTextBox.Text
        _ClntID = Me.CustIDTextBox.Text

        'Assign Values
        _TableID = 2
        _TransType = 2 'PO
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Purchase Order"
        JournNoGen = "PO "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EditPOButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditPOButton.Click

        If Me.POJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No record selected for this Action ... "
        Else

            'Assign Values
            _TableID = 2
            _TransType = 2 'PO
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Purchase Order"
            JournNoGen = "PO "

            Dim MyID As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOID).Value
            Dim MyTransAct As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOActID).Value
            Dim MyTransClass As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOClassID).Value
            Dim MySupplier As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOSuppilerID).Value
            Dim MyCustomer As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOCustomerID).Value
            Dim MyDepositTo As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPODepositToID).Value
            Dim MyPymtMtd As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOPymtMtdID).Value

            Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub ClonePOButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClonePOButton.Click

        If Me.POJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No record selected for this Action ... "
        Else

            'Assign Values
            _TableID = 2
            _TransType = 2 'PO
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Purchase Order"
            JournNoGen = "PO "

            Dim MyID As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOID).Value
            Dim MyTransAct As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOActID).Value
            Dim MyTransClass As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOClassID).Value
            Dim MySupplier As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOSuppilerID).Value
            Dim MyCustomer As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOCustomerID).Value
            Dim MyDepositTo As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPODepositToID).Value
            Dim MyPymtMtd As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOPymtMtdID).Value

            Call CloneJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub DeletePOButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeletePOButton.Click

        If Me.POJournalDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.POJournalDataGridView.CurrentRow.Cells(dPOID).Value
            Call DeleteJournal(MyID)
            Call RefreshJournalList()

        End If
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

    End Sub

#End Region

#Region "Bills"

    Private Sub NewBillButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewBillButton.Click

        _ActID = Me.AccountIDTextBox.Text
        _ClntID = Me.CustIDTextBox.Text

        'Assign Values
        _TableID = 2
        _TransType = 4 'Bill
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Bill "
        JournNoGen = "Bill "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EditBillButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditBillButton.Click

        If Me.BillsJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No record selected for this Action ... "
        Else

            'Assign Values
            _TableID = 2
            _TransType = 4 'Bill
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Bill "
            JournNoGen = "Bill "

            Dim MyID As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillID).Value
            Dim MyTransAct As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillActID).Value
            Dim MyTransClass As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillClassID).Value
            Dim MySupplier As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillSuppilerID).Value
            Dim MyCustomer As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillCustomerID).Value
            Dim MyDepositTo As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillDepositToID).Value
            Dim MyPymtMtd As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillPymtMtdID).Value

            Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub CloneBillButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneBillButton.Click

        If Me.BillsJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No record selected for this Action ... "
        Else

            'Assign Values
            _TableID = 2
            _TransType = 4 'Bill
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Bill "
            JournNoGen = "Bill "

            Dim MyID As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillID).Value
            Dim MyTransAct As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillActID).Value
            Dim MyTransClass As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillClassID).Value
            Dim MySupplier As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillSuppilerID).Value
            Dim MyCustomer As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillCustomerID).Value
            Dim MyDepositTo As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillDepositToID).Value
            Dim MyPymtMtd As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillPymtMtdID).Value

            Call CloneJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub DeleteBillButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteBillButton.Click

        If Me.BillsJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            Dim MyID As Integer = Me.BillsJournalDataGridView.CurrentRow.Cells(dBillID).Value
            Call DeleteJournal(MyID)
            Call RefreshJournalList()

        End If
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

    End Sub

#End Region

#Region "Payments"

    Private Sub NewPymtButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewPymtButton.Click

        _ActID = Me.AccountIDTextBox.Text
        _ClntID = Me.CustIDTextBox.Text

        'Assign Values
        _TableID = 2
        _TransType = 3 'Pay Bill
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Pay Bill "
        JournNoGen = "PB "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EditPymtButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditPymtButton.Click

        If Me.PaymentsJournalDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            'Assign Values
            _TableID = 2
            _TransType = 3 'Pay Bill
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Pay Bill "
            JournNoGen = "PB "

            Dim MyID As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtID).Value
            Dim MyTransAct As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtActID).Value
            Dim MyTransClass As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtClassID).Value
            Dim MySupplier As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtSuppilerID).Value
            Dim MyCustomer As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtCustomerID).Value
            Dim MyDepositTo As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtDepositToID).Value
            Dim MyPymtMtd As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtPymtMtdID).Value

            Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub ClonePymtButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClonePymtButton.Click

        If Me.PaymentsJournalDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            'Assign Values
            _TableID = 2
            _TransType = 3 'Pay Bill
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Pay Bill "
            JournNoGen = "PB "

            Dim MyID As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtID).Value
            Dim MyTransAct As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtActID).Value
            Dim MyTransClass As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtClassID).Value
            Dim MySupplier As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtSuppilerID).Value
            Dim MyCustomer As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtCustomerID).Value
            Dim MyDepositTo As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtDepositToID).Value
            Dim MyPymtMtd As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtPymtMtdID).Value

            Call CloneJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub DeletePymtButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeletePymtButton.Click

        If Me.PaymentsJournalDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtID).Value
            Call DeleteJournal(MyID)
            Call RefreshJournalList()

        End If
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

    End Sub

#End Region

#Region "Debit Notes"

    Private Sub NewDrNoteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewDrNoteButton.Click

        _ActID = Me.AccountIDTextBox.Text
        _ClntID = Me.CustIDTextBox.Text

        'Assign Values
        _TableID = 2
        _TransType = 12 'Debit Memo
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Debit Memo"
        JournNoGen = "DrM "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EditDrNoteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditDrNoteButton.Click

        If Me.DrNotesJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No record selected for this Action ... "
        Else

            'Assign Values
            _TableID = 2
            _TransType = 12 'Debit Memo
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Debit Memo"
            JournNoGen = "DrM "

            Dim MyID As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteID).Value
            Dim MyTransAct As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteActID).Value
            Dim MyTransClass As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteClassID).Value
            Dim MySupplier As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteSuppilerID).Value
            Dim MyCustomer As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteCustomerID).Value
            Dim MyDepositTo As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteDepositToID).Value
            Dim MyPymtMtd As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNotePymtMtdID).Value

            Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub CloneDrNoteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneDrNoteButton.Click

        If Me.DrNotesJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No record selected for this Action ... "
        Else

            'Assign Values
            _TableID = 2
            _TransType = 12 'Debit Memo
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Debit Memo"
            JournNoGen = "DrM "

            Dim MyID As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteID).Value
            Dim MyTransAct As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteActID).Value
            Dim MyTransClass As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteClassID).Value
            Dim MySupplier As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteSuppilerID).Value
            Dim MyCustomer As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteCustomerID).Value
            Dim MyDepositTo As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteDepositToID).Value
            Dim MyPymtMtd As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNotePymtMtdID).Value

            Call CloneJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub DeleteDrNoteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteDrNoteButton.Click

        If Me.DrNotesJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            Dim MyID As Integer = Me.DrNotesJournalDataGridView.CurrentRow.Cells(dDrNoteID).Value
            Call DeleteJournal(MyID)
            Call RefreshJournalList()

        End If
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

    End Sub

#End Region

#Region "Tab Control"

    Private Sub SupplierTabControl_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SupplierTabControl.SelectedIndexChanged

        If Me.SupplierTabControl.SelectedTab Is Me.POTab Then 'PO Tab

            Me.POJournalDataGridJournalID.Visible = False
            Me.POJournalDataGridView.Focus()
            Journ = "Purchase Order"

        ElseIf Me.SupplierTabControl.SelectedTab Is Me.BillTab Then 'Bills Tab

            Me.BillsJournalDataGridJournalID.Visible = False
            Me.BillsJournalDataGridView.Focus()
            Journ = "Bill"

        ElseIf Me.SupplierTabControl.SelectedTab Is Me.PaymentsTab Then 'Payment Tab

            Me.PaymentsJournalDataGridJournalID.Visible = False
            Me.PaymentsJournalDataGridView.Focus()
            Journ = "Payment"

        ElseIf Me.SupplierTabControl.SelectedTab Is Me.DrNoteTab Then 'Dr Note Tab

            Me.DrNotesJournalDataGridJournalID.Visible = False
            Me.DrNotesJournalDataGridView.Focus()
            Journ = "Debit Note"

        End If

    End Sub

#End Region

#Region "Enable/Disable Buttons procedures"

    Private Sub EnableDisableButtons()

        Call POEnableDisableButtons()
        Call BillsEnableDisableButtons()
        Call PaymentsEnableDisableButtons()
        Call DrNotesEnableDisableButtons()

    End Sub

    Private Sub POEnableDisableButtons()

        If Me.POJournalDataGridView.RowCount = 0 Then

            DeletePOButton.Enabled = False
            ClonePOButton.Enabled = False
            EditPOButton.Enabled = False

        Else

            DeletePOButton.Enabled = True
            ClonePOButton.Enabled = True
            EditPOButton.Enabled = True

        End If

    End Sub

    Private Sub BillsEnableDisableButtons()

        If Me.BillsJournalDataGridView.RowCount = 0 Then

            DeleteBillButton.Enabled = False
            CloneBillButton.Enabled = False
            EditBillButton.Enabled = False

        Else

            DeleteBillButton.Enabled = True
            CloneBillButton.Enabled = True
            EditBillButton.Enabled = True

        End If

    End Sub

    Private Sub PaymentsEnableDisableButtons()

        If Me.PaymentsJournalDataGridView.RowCount = 0 Then

            DeletePymtButton.Enabled = False
            ClonePymtButton.Enabled = False
            EditPymtButton.Enabled = False

        Else

            DeletePymtButton.Enabled = True
            ClonePymtButton.Enabled = True
            EditPymtButton.Enabled = True

        End If

    End Sub

    Private Sub DrNotesEnableDisableButtons()

        If Me.DrNotesJournalDataGridView.RowCount = 0 Then

            DeleteDrNoteButton.Enabled = False
            CloneDrNoteButton.Enabled = False
            EditDrNoteButton.Enabled = False

        Else

            DeleteDrNoteButton.Enabled = True
            CloneDrNoteButton.Enabled = True
            EditDrNoteButton.Enabled = True

        End If

    End Sub

#End Region

    Private Sub POJournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles POJournalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub BillsJournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles BillsJournalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub PaymentsJournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles PaymentsJournalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub DrNotesJournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DrNotesJournalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub POJournalDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles POJournalDataGridView.CellContentClick

    End Sub


    Private Sub POJournalDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles POJournalDataGridView.GotFocus

        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()

    End Sub

    Private Sub BillsJournalDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles BillsJournalDataGridView.GotFocus

        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()

    End Sub

    Private Sub PaymentsJournalDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles PaymentsJournalDataGridView.GotFocus

        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()

    End Sub

    Private Sub DrNotesJournalDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DrNotesJournalDataGridView.GotFocus

        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()

    End Sub

End Class