

Imports System.Windows.Forms
Imports System.Data.SqlClient

Public Class CustomerManager

    Dim dQuotID As Integer
    Dim dQuotActID As Integer
    Dim dQuotClassID As Integer
    Dim dQuotSuppilerID As Integer
    Dim dQuotCustomerID As Integer
    Dim dQuotDepositToID As Integer
    Dim dQuotPymtMtdID As Integer

    Dim dInvID As Integer
    Dim dInvActID As Integer
    Dim dInvClassID As Integer
    Dim dInvSuppilerID As Integer
    Dim dInvCustomerID As Integer
    Dim dInvDepositToID As Integer
    Dim dInvPymtMtdID As Integer

    Dim dPymtID As Integer
    Dim dPymtActID As Integer
    Dim dPymtClassID As Integer
    Dim dPymtSuppilerID As Integer
    Dim dPymtCustomerID As Integer
    Dim dPymtDepositToID As Integer
    Dim dPymtPymtMtdID As Integer

    Dim dCrNoteID As Integer
    Dim dCrNoteActID As Integer
    Dim dCrNoteClassID As Integer
    Dim dCrNoteSuppilerID As Integer
    Dim dCrNoteCustomerID As Integer
    Dim dCrNoteDepositToID As Integer
    Dim dCrNotePymtMtdID As Integer

#Region "Form Load"

    Private Sub CustomerManager_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub CustomerManager_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Call GridAssignment()

        Me.ItemTypesTableAdapter.Fill(Me.MyDataSet.ItemTypes)
        Me.ValuationMethodTableAdapter.Fill(Me.MyDataSet.ValuationMethod)
        Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)
        Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
        Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
        Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()

    End Sub

    Private Sub GridAssignment()

        Me.dQuotID = Me.QuotationsJournalDataGridJournalID.DisplayIndex
        dQuotActID = Me.QuotationsJournalDataGridAccountID.DisplayIndex
        dQuotClassID = Me.QuotationsJournalDataGridClassID.DisplayIndex
        dQuotSuppilerID = Me.QuotationsJournalDataGridProviderID.DisplayIndex
        dQuotCustomerID = Me.QuotationsJournalDataGridNameID.DisplayIndex
        dQuotDepositToID = Me.QuotationsJournalDataGridActDepositedTo.DisplayIndex
        dQuotPymtMtdID = Me.QuotationsJournalDataGridPymtMethodID.DisplayIndex

        Me.dInvID = Me.InvoicesJournalDataGridJournalID.DisplayIndex
        dInvActID = Me.InvoicesJournalDataGridAccountID.DisplayIndex
        dInvClassID = Me.InvoicesJournalDataGridClassID.DisplayIndex
        dInvSuppilerID = Me.InvoicesJournalDataGridProviderID.DisplayIndex
        dInvCustomerID = Me.InvoicesJournalDataGridCustomerID.DisplayIndex
        dInvDepositToID = Me.InvoicesJournalDataGridActDepositedTo.DisplayIndex
        dInvPymtMtdID = Me.InvoicesJournalDataGridPymtMethodID.DisplayIndex

        Me.dPymtID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dPymtActID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dPymtClassID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dPymtSuppilerID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dPymtCustomerID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dPymtDepositToID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dPymtPymtMtdID = Me.PaymentsJournalDataGridJournalID.DisplayIndex

        Me.dCrNoteID = Me.CrNotesJournalDataGridJournalID.DisplayIndex
        dCrNoteActID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dCrNoteClassID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dCrNoteSuppilerID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dCrNoteCustomerID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dCrNoteDepositToID = Me.PaymentsJournalDataGridJournalID.DisplayIndex
        dCrNotePymtMtdID = Me.PaymentsJournalDataGridJournalID.DisplayIndex

    End Sub

#End Region

#Region "Quotations"

    Private Sub NewQuotationButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewQuotationButton.Click

        _ActID = Me.AccountIDTextBox.Text
        _ClntID = Me.CustIDTextBox.Text

        'Assign Values
        _TableID = 1
        _TransType = 20 'Estimate
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Estimate"
        JournNoGen = "Est "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EditQuotationButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditQuotationButton.Click

        If Me.QuotationsJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            'Assign Values
            _TableID = 1
            _TransType = 20 'Estimate
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = False 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Estimate"
            JournNoGen = "Est "

            Dim MyID As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotID).Value

            Dim MyTransAct As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotActID).Value
            Dim MyTransClass As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotClassID).Value
            Dim MySupplier As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotSuppilerID).Value
            Dim MyCustomer As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotCustomerID).Value
            Dim MyDepositTo As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotDepositToID).Value
            Dim MyPymtMtd As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotPymtMtdID).Value

            Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub CloneQuotationButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneQuotationButton.Click

        If Me.QuotationsJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            'Assign Values
            _TableID = 1
            _TransType = 20 'Estimate
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = False 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Estimate"
            JournNoGen = "Est "

            Dim MyID As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotID).Value
            Dim MyTransAct As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotActID).Value
            Dim MyTransClass As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotClassID).Value
            Dim MySupplier As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotSuppilerID).Value
            Dim MyCustomer As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotCustomerID).Value
            Dim MyDepositTo As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotDepositToID).Value
            Dim MyPymtMtd As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotPymtMtdID).Value

            Call CloneJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub DeleteQuotationButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteQuotationButton.Click

        If Me.QuotationsJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            Dim MyID As Integer = Me.QuotationsJournalDataGridView.CurrentRow.Cells(dQuotID).Value
            Call DeleteJournal(MyID)
            Call RefreshJournalList()

        End If
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

    End Sub

#End Region

#Region "Invoices"

    Private Sub NewInvoiceButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewInvoiceButton.Click

        _ActID = Me.AccountIDTextBox.Text
        _ClntID = Me.CustIDTextBox.Text

        'Assign Values
        _TableID = 1
        _TransType = 1 'Invoice
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Invoice"
        JournNoGen = "Inv "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EditInvoiceButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditInvoiceButton.Click

        If Me.InvoicesJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            'Assign Values
            _TableID = 1
            _TransType = 1 'Invoice
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Invoice"
            JournNoGen = "Inv "

            Dim MyID As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvID).Value
            Dim MyTransAct As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvActID).Value
            Dim MyTransClass As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvClassID).Value
            Dim MySupplier As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvSuppilerID).Value
            Dim MyCustomer As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvCustomerID).Value
            Dim MyDepositTo As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvDepositToID).Value
            Dim MyPymtMtd As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvPymtMtdID).Value

            Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub CloneInvoiceButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneInvoiceButton.Click

        If Me.InvoicesJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            'Assign Values
            _TableID = 1
            _TransType = 1 'Invoice
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Invoice"
            JournNoGen = "Inv "

            Dim MyID As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvID).Value
            Dim MyTransAct As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvActID).Value
            Dim MyTransClass As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvClassID).Value
            Dim MySupplier As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvSuppilerID).Value
            Dim MyCustomer As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvCustomerID).Value
            Dim MyDepositTo As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvDepositToID).Value
            Dim MyPymtMtd As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvPymtMtdID).Value

            Call CloneJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub DeleteInvoiceButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteInvoiceButton.Click

        If Me.InvoicesJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            Dim MyID As Integer = Me.InvoicesJournalDataGridView.CurrentRow.Cells(dInvID).Value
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
        _TableID = 1
        _TransType = 5 'Recieve Payment
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Recieve Payment"
        JournNoGen = "RP "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EditPymtButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditPymtButton.Click

        If Me.PaymentsJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            'Assign Values
            _TableID = 1
            _TransType = 5 'Recieve Payment
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Recieve Payment"
            JournNoGen = "RP "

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
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            'Assign Values
            _TableID = 1
            _TransType = 5 'Recieve Payment
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Recieve Payment"
            JournNoGen = "RP "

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
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            Dim MyID As Integer = Me.PaymentsJournalDataGridView.CurrentRow.Cells(dPymtID).Value
            Call DeleteJournal(MyID)
            Call RefreshJournalList()

        End If
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

    End Sub

#End Region

#Region "Credit Notes"

    Private Sub NewCrNoteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewCrNoteButton.Click

        _ActID = Me.AccountIDTextBox.Text
        _ClntID = Me.CustIDTextBox.Text

        'Assign Values
        _TableID = 1
        _TransType = 11 'Credit Memo
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Credit Memo"
        JournNoGen = "CrM "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EditCrNoteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditCrNoteButton.Click

        If Me.CrNotesJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            'Assign Values
            _TableID = 1
            _TransType = 11 'Credit Memo
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Credit Memo"
            JournNoGen = "CrM "

            Dim MyID As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteID).Value
            Dim MyTransAct As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteActID).Value
            Dim MyTransClass As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteClassID).Value
            Dim MySupplier As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteSuppilerID).Value
            Dim MyCustomer As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteCustomerID).Value
            Dim MyDepositTo As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteDepositToID).Value
            Dim MyPymtMtd As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNotePymtMtdID).Value

            Call EditJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub CloneCrNoteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneCrNoteButton.Click

        If Me.CrNotesJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            'Assign Values
            _TableID = 1
            _TransType = 11 'Credit Memo
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Credit Memo"
            JournNoGen = "CrM "

            Dim MyID As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteID).Value
            Dim MyTransAct As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteActID).Value
            Dim MyTransClass As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteClassID).Value
            Dim MySupplier As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteSuppilerID).Value
            Dim MyCustomer As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteCustomerID).Value
            Dim MyDepositTo As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteDepositToID).Value
            Dim MyPymtMtd As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNotePymtMtdID).Value

            Call CloneJournal(MyID, MyTransAct, MyTransClass, MySupplier, MyCustomer, MyDepositTo, MyPymtMtd)
            Call RefreshJournalList()

        End If

    End Sub

    Private Sub DeleteCrNoteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteCrNoteButton.Click

        If Me.CrNotesJournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Record for this action ...!"
        Else

            Dim MyID As Integer = Me.CrNotesJournalDataGridView.CurrentRow.Cells(dCrNoteID).Value
            Call DeleteJournal(MyID)
            Call RefreshJournalList()

        End If
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

    End Sub

#End Region


#Region "Tab Control"

    Private Sub CustomerTabControl_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CustomerTabControl.SelectedIndexChanged

        If Me.CustomerTabControl.SelectedTab Is Me.QuotationsTabPage Then 'Quotation Tab

            Me.QuotationsJournalDataGridJournalID.Visible = False
            Me.QuotationsJournalDataGridView.Focus()
            Call QuotationsEnableDisableButtons()
            Journ = "Quotation"

        ElseIf Me.CustomerTabControl.SelectedTab Is Me.InvoicesTabPage Then 'Invoice Tab

            Me.InvoicesJournalDataGridJournalID.Visible = False
            Me.InvoicesJournalDataGridView.Focus()
            Call InvoicesEnableDisableButtons()
            Journ = "Invoice"

        ElseIf Me.CustomerTabControl.SelectedTab Is Me.PaymentsTabPage Then 'Payment Tab

            Me.PaymentsJournalDataGridJournalID.Visible = False
            Me.PaymentsJournalDataGridView.Focus()
            Call PaymentsEnableDisableButtons()
            Journ = "Payment"

        ElseIf Me.CustomerTabControl.SelectedTab Is Me.CrNoteTabPage Then 'Cr Note Tab

            Me.CrNotesJournalDataGridJournalID.Visible = False
            Me.CrNotesJournalDataGridView.Focus()
            Call CrNotesEnableDisableButtons()
            Journ = "Credit Notes"

        End If

    End Sub

#End Region

#Region "Enable/Disable Buttons "

    Private Sub EnableDisableButtons()

        Call QuotationsEnableDisableButtons()
        Call InvoicesEnableDisableButtons()
        Call PaymentsEnableDisableButtons()
        Call CrNotesEnableDisableButtons()

    End Sub

    Private Sub QuotationsEnableDisableButtons()

        If Me.QuotationsJournalDataGridView.RowCount = 0 Then

            DeleteQuotationButton.Enabled = False
            CloneQuotationButton.Enabled = False
            EditQuotationButton.Enabled = False

        Else

            DeleteQuotationButton.Enabled = True
            CloneQuotationButton.Enabled = True
            EditQuotationButton.Enabled = True

        End If

    End Sub

    Private Sub InvoicesEnableDisableButtons()

        If Me.InvoicesJournalDataGridView.RowCount = 0 Then

            DeleteInvoiceButton.Enabled = False
            CloneInvoiceButton.Enabled = False
            EditInvoiceButton.Enabled = False

        Else

            DeleteInvoiceButton.Enabled = True
            CloneInvoiceButton.Enabled = True
            EditInvoiceButton.Enabled = True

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

    Private Sub CrNotesEnableDisableButtons()

        If Me.CrNotesJournalDataGridView.RowCount = 0 Then

            DeleteCrNoteButton.Enabled = False
            CloneCrNoteButton.Enabled = False
            EditCrNoteButton.Enabled = False

        Else

            DeleteCrNoteButton.Enabled = True
            CloneCrNoteButton.Enabled = True
            EditCrNoteButton.Enabled = True

        End If

    End Sub

#End Region

    Private Sub QuotationsJournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles QuotationsJournalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub CrNotesJournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles CrNotesJournalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub PaymentsJournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles PaymentsJournalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub InvoicesJournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles InvoicesJournalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub QuotationsJournalDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles QuotationsJournalDataGridView.CellContentClick

    End Sub

    Private Sub QuotationsJournalDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles QuotationsJournalDataGridView.GotFocus

        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()

    End Sub

    Private Sub CrNotesJournalDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles CrNotesJournalDataGridView.GotFocus

        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()

    End Sub

    Private Sub PaymentsJournalDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles PaymentsJournalDataGridView.GotFocus

        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()

    End Sub

    Private Sub InvoicesJournalDataGridView_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles InvoicesJournalDataGridView.GotFocus

        'Call procedure to enable and disable buttons
        Call EnableDisableButtons()

    End Sub

End Class