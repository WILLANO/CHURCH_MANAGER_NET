Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data

Public Class PettyCash

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False
    Dim count As Integer = 0
    Dim Acccount As Integer = 0
    Private _employeeID As Integer
    Private _PAccountID As Integer

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmployeeID() As Integer
        Get
            Return _employeeID
        End Get
        Set(ByVal value As Integer)
            _employeeID = value

        End Set
    End Property

    Public Property AccountsID() As Integer
        Get
            Return _PAccountID
        End Get
        Set(ByVal value As Integer)
            _PAccountID = value

        End Set
    End Property

#Region "Declarations"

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
    Dim BSActivityID As Integer
    Dim BSdLUpdated As Integer

#End Region


    Private Sub PettyCash_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub PettyCash_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        FrmClosing = True
        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Sub PettyCash_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
    End Sub

    Private Sub PettyCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Me.JournalPLPettyCashTableAdapter.Fill(Me.MyDataSet.JournalPLPettyCash)
        'Me.JournalBSPettyCashTableAdapter.Fill(Me.MyDataSet.JournalBSPettyCash)
        Me.MyTabControl.SelectedTab = ItemsRequestedTabPage
        Me.MyTabControl.SelectedTab = ExpensesTab
        Me.MyTabControl.SelectedTab = ItemsTab

        Me.MyTabControl.TabPages.Remove(Me.ItemsTab)
        Me.DialogJournalBSDataGridView.Enabled = False

        Call IndexAssignment()

        Me.DialogJournalBSItemsBindingSource.Filter = "ItemTypeID = 2"
        Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID IN(11, 12) And AccountID <> 54"

        ' Me.DialogJournalPLAccountsBindingSource.Filter = "AccountTypeID = 11 Or AccountTypeID = 12"

        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.DeliveryModeTableAdapter.Fill(Me.MyDataSet.DeliveryMode)
        Me.BasisTableAdapter.Fill(Me.MyDataSet.Basis)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)

        'Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)
        'Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
        Me.ActivityBindingSource.Filter = "Closed = False"
        Me.ActivityBindingSource1.Filter = "Closed = False"

        Call LoadEmployeeList()
        Call LoadAccountList()
        Call LoadClassList()
        Call LoadRequisitionList()

        FormatMe(Me.PettyCashAcBalTextBox)
        FormatMe(Me.EmpARBalTextBox)
        FormatMe(Me.BalanceTextBox)
        FormatMe(Me.SpendTextBox)
        FormatMe(Me.BalReceivedTextBox)

        Me.TotalSpendLabel.Text = "Total Amt to issue:"
        Me.BalanceTextBox.Visible = False
        Me.BalanceLabel.Visible = False
        Me.BalReceivedCheckBox.Visible = False
        Me.BalReceivedTextBox.Visible = False

        'Added

        ' Me.SplitContainer2.Panel2Collapsed = True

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
        BSActivityID = Me.dgvActivityID.DisplayIndex
        BSdLUpdated = Me.DialogJournalBSDataGridLastUpdated.DisplayIndex

    End Sub


    Private Sub LoadEmployeeList()

        Dim item As ListItem 'this is a class file


        Try

            Me.EmployeeComboBox.Items.Clear()
            Me.EmployeeComboBox.BeginUpdate()

            Dim selIndex As Integer = 0
            count = 0

            Dim MyID As Integer = 0
            Dim coNam As String = ""
            Dim FNam As String = ""
            Dim SNam As String = ""
            Dim MNam As String = ""
            Dim EmpNo As String = ""
            Dim myName As String = ""

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim str As String = "SELECT * FROM Employee WHERE isEmployee = True"
            rows.CommandText = str
            rows.Connection = con
            dr = rows.ExecuteReader()
            Do While dr.Read()

                MyID = 0
                coNam = ""
                FNam = ""
                SNam = ""
                MNam = ""
                EmpNo = ""

                If Not dr("EmployeeID") Is DBNull.Value Then MyID = dr("EmployeeID")
                If Not dr("CompanyName") Is DBNull.Value Then coNam = dr("CompanyName")
                If Not dr("FirstName") Is DBNull.Value Then FNam = dr("FirstName")
                If Not dr("Surname") Is DBNull.Value Then SNam = dr("Surname")
                If Not dr("MiddleName") Is DBNull.Value Then MNam = dr("MiddleName")
                If Not dr("EmpNo") Is DBNull.Value Then EmpNo = dr("EmpNo")
                myName = SNam & " " & FNam & " " & MNam & " - " & EmpNo

                item = New ListItem(myName, MyID)
                count += 1

                If MyID = _employeeID Then selIndex = count
                Me.EmployeeComboBox.Items.Add(item)

                'count += 1

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            If con.State = ConnectionState.Open Then con.Close()

            Me.EmployeeComboBox.Items.Add("- - -")
            Me.EmployeeComboBox.Items.Add("Add Church Leader...")
            Me.EmployeeComboBox.EndUpdate()

            If count = 0 Then
                Me.EmployeeComboBox.SelectedIndex = -1
                Me.EmployeeComboBox.Text = "-No Church Leader-"
            Else
                Me.EmployeeComboBox.SelectedIndex = -1
                Me.EmployeeComboBox.Text = "-Select Church Leader-"
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load church Leade", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentEmployeeID() As Integer

        If Me.EmployeeComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.EmployeeComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadAccountList()

        Dim item As ListItem 'this is a class file


        Try

            Me.PettyCashAcComboBox.Items.Clear()
            Me.PettyCashAcComboBox.BeginUpdate()

            Dim selIndex As Integer = 0
            Acccount = 0

            Dim MyID As Integer = 0
            Dim Nam As String = ""
            Dim MyNam As String = ""
            Dim AcNo As String = ""

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim str As String = "SELECT * FROM Accounts WHERE AccountTypeID = 6"
            rows.CommandText = str
            rows.Connection = con
            dr = rows.ExecuteReader()
            Do While dr.Read()

                MyID = 0
                Nam = ""
                MyNam = ""

                If Not dr("AccountID") Is DBNull.Value Then MyID = dr("AccountID")
                If Not dr("Account") Is DBNull.Value Then Nam = dr("Account")
                If Not dr("AccountNo") Is DBNull.Value Then AcNo = dr("AccountNo")
                MyNam = Nam & " - " & AcNo

                item = New ListItem(MyNam, MyID)
                Me.PettyCashAcComboBox.Items.Add(item)

                Acccount += 1

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            If con.State = ConnectionState.Open Then con.Close()

            Me.PettyCashAcComboBox.Items.Add("---")
            Me.PettyCashAcComboBox.Items.Add("Add PettyCash Account")
            Me.PettyCashAcComboBox.EndUpdate()

            If Acccount = 0 Then
                Me.PettyCashAcComboBox.SelectedIndex = -1
                Me.PettyCashAcComboBox.Text = "-No Accounts-"
            Else
                Me.PettyCashAcComboBox.SelectedIndex = -1
                Me.PettyCashAcComboBox.Text = "-Select Account-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Account", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentAccountID() As Integer

        If Me.PettyCashAcComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.PettyCashAcComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Dim ValDepartmentID As Integer = 0

    Private Sub EmployeeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeComboBox.SelectedIndexChanged

        If FrmShown And Not FrmClosing Then

            MainMDI.StatusLabel.Text = "Ready"
            If Me.EmployeeComboBox.SelectedIndex = count Then
                Me.EmployeeComboBox.SelectedIndex = -1
                Me.EmployeeComboBox.Text = "-Select ChurchLeader-"

            ElseIf Me.EmployeeComboBox.SelectedIndex = count + 1 Then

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

                Call LoadEmployeeList()
            End If


            Dim MyID As Integer = 0
            If Me.EmployeeComboBox.SelectedIndex > -1 Then
                MyID = GetCurrentEmployeeID()
            End If

            Me.EmpARBalTextBox.Text = GetEmpARBal(MyID)
            FormatMe(Me.EmpARBalTextBox)

            'Get Related Requisition IDS

            If Me.IssueRadioButton.Checked Then
                'Get all his requ
                Call LoadRequisitionList(MyID)

            End If
            If Not Me.IssueRadioButton.Checked Then
                Me.DialogJournalPLBindingsource.DataSource = myGetData("SELECT * FROM JournalPLPettyCash WHERE EmployeeID = " & MyID)
                Me.DialogJournalBSBindingsource.DataSource = myGetData("SELECT * FROM JournalBSPettyCash WHERE EmployeeID = " & MyID)
                Call GetTotals()

            End If


            If con.State = ConnectionState.Open Then con.Close()
        End If

    End Sub

    Private Sub PettyCashAcComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PettyCashAcComboBox.SelectedIndexChanged

        If FrmShown And Not FrmClosing Then

            MainMDI.StatusLabel.Text = "Ready"


            If Me.PettyCashAcComboBox.SelectedIndex = Acccount Then
                Me.PettyCashAcComboBox.SelectedIndex = -1
                Me.PettyCashAcComboBox.Text = "-Select PettyCash Account-"

            ElseIf Me.PettyCashAcComboBox.SelectedIndex = Acccount + 1 Then

                Call AddMessage()

                Dim frm As New AccountsDialog

                With frm

                    .DataSource = .MyDataSet
                    .AccountID = 0
                    .AccountTypeID = 6
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False

                End With

                frm.ShowDialog()
                frm = Nothing
                Call LoadAccountList()
                Me.PettyCashAcComboBox.Text = "-Select PettyCash Account-"
            End If

            Dim MyID As Integer = 0
            If Me.PettyCashAcComboBox.SelectedIndex > -1 Then
                MyID = GetCurrentAccountID()
            End If

            Me.PettyCashAcBalTextBox.Text = GetBankBalance(MyID, Date.Today(), False)
            FormatMe(Me.PettyCashAcBalTextBox)


            If con.State = ConnectionState.Open Then con.Close()
        End If

    End Sub


    Private Function GetEmpARBal(ByVal EmpID As Integer)

        Dim myBal As Double = 0.0
        Dim amt As Double = 0.0
        Dim myDated As Date = Date.Today()
        Dim DrCrID As Integer = 0
        Dim Rate As Double = 0.0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand

        Dim myStr As String = "SELECT Amount, DrCrID, Dated, ExchangeRate FROM ActPosting WHERE TableID = 2 And AccountID = 11 And NameID = " & EmpID
        myStr = "SELECT Amount, DrCrID, Dated, ExchangeRate FROM ActPosting WHERE TableID = 2 And AccountID = 11 And PayeeNameID = " & EmpID

        Rows.CommandText = myStr
        Rows.Connection = con
        dr = Rows.ExecuteReader()

        Do While dr.Read()

            DrCrID = 0
            amt = 0.0
            Rate = 0.0

            If Not dr("Amount") Is DBNull.Value Then amt = dr("Amount")
            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("ExchangeRate") Is DBNull.Value Then Rate = dr("ExchangeRate")

            If DrCrID = 1 Then myBal += (amt * Rate) Else myBal -= (amt * Rate)

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Return myBal

    End Function


    Private Sub IssueRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IssueRadioButton.CheckedChanged

        If FrmShown And Not FrmClosing Then
            If Me.IssueRadioButton.Checked Then

                Me.TotalSpendLabel.Text = "Total Amt to issue:"
                Me.BalanceTextBox.Visible = False
                Me.BalanceLabel.Visible = False
                Me.BalReceivedCheckBox.Visible = False
                Me.BalReceivedTextBox.Visible = False

                MainMDI.StatusLabel.Text = "Ready"

                Me.DialogJournalPLBindingsource.DataSource = myGetData("SELECT * FROM JournalPLPettyCash WHERE EmployeeID = " & 0)
                Me.DialogJournalBSBindingsource.DataSource = myGetData("SELECT * FROM JournalBSPettyCash WHERE EmployeeID = " & 0)
                Call GetTotals()
                'DialogJournalClassIDLabel.Visible = False
                'ClassIDComboBox.Visible = False
                'DialogJournalClassEditButton.Visible = False

                Me.MyTabControl.TabPages.Remove(Me.ItemsTab)
                Me.MyTabControl.SelectedTab = ItemsRequestedTabPage
                Me.MyTabControl.SelectedTab = ExpensesTab
                ' Me.MyTabControl.SelectedTab = ItemsRequestedTabPage

            End If
        End If


    End Sub

    Private Sub ReconcileRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReconcileRadioButton.CheckedChanged

        If FrmShown And Not FrmClosing Then
            If Me.ReconcileRadioButton.Checked Then

                MainMDI.StatusLabel.Text = "Ready"
                Me.TotalSpendLabel.Text = "Total Amt Spend:"
                Me.BalanceTextBox.Visible = True
                Me.BalanceLabel.Visible = True
                Me.BalReceivedCheckBox.Visible = True
                Me.BalReceivedTextBox.Visible = True
                Me.BalReceivedCheckBox.Text = "Bal Recieved"

                Dim EmpID As Integer = 0
                If Me.EmployeeComboBox.SelectedIndex > -1 Then EmpID = GetCurrentEmployeeID()
                Me.DialogJournalPLBindingsource.DataSource = myGetData("SELECT * FROM JournalPLPettyCash WHERE EmployeeID = " & EmpID)
                Me.DialogJournalBSBindingsource.DataSource = myGetData("SELECT * FROM JournalBSPettyCash WHERE EmployeeID = " & EmpID)
                Call GetTotals()

                DialogJournalClassIDLabel.Visible = True
                ClassIDComboBox.Visible = True
                DialogJournalClassEditButton.Visible = True

                '    Me.MyTabControl.TabPages.Remove(Me.ItemsRequestedTabPage)
                Me.MyTabControl.SelectedTab = ExpensesTab
                '   Me.MyTabControl.SelectedTab = ItemsTab
                Me.MyTabControl.SelectedTab = ItemsRequestedTabPage


            Else

            End If
        End If


    End Sub

    Private Sub DialogJournalBSDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles DialogJournalBSDataGridView.CellBeginEdit

        MainMDI.StatusLabel.Text = "Ready"

        Dim BSIDIndex As Integer = Me.DialogJournalBSDataGridJournalBSID.DisplayIndex
        Dim JIDIndex As Integer = Me.DialogJournalBSDataGridJournalID.DisplayIndex
        Dim ModeIDIndex As Integer = Me.JournalBSdgridDeliveryModeID.DisplayIndex
        Dim TaxIDIndex As Integer = Me.DialogJournalBSDataGridTaxID.DisplayIndex
        Dim TaxAmtIndex As Integer = Me.DialogJournalBSDataGridTaxAmt.DisplayIndex
        Dim RateIndex As Integer = Me.DialogJournalBSDataGridRate.DisplayIndex
        Dim AmtIndex As Integer = Me.DialogJournalBSDataGridAmount.DisplayIndex
        Dim ActIndex As Integer = Me.DialogJournalBSDataGridAccountID.DisplayIndex
        Dim ActIDIndex As Integer = Me.dgvActivityID.DisplayIndex
        Dim ReconIndex As Integer = Me.DialogJournalBSDataGridReconciled.DisplayIndex
        Dim DrCrIndex As Integer = Me.DialogJournalBSDataGridDrCrID.DisplayIndex
        Dim LUpdatedIndex As Integer = Me.DialogJournalBSDataGridLastUpdated.DisplayIndex



        Me.DialogJournalBSDataGridView.CurrentRow.Cells(JIDIndex).Value = 0
        Me.DialogJournalBSDataGridView.CurrentRow.Cells(DrCrIndex).Value = _JDCrDrID
        Me.DialogJournalBSDataGridView.CurrentRow.Cells(LUpdatedIndex).Value = Date.Now()

        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value Is DBNull.Value Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value = 0
        End If
        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value Is Nothing Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value = 0
        End If

        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ModeIDIndex).Value Is DBNull.Value Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ModeIDIndex).Value = 1
        End If
        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ModeIDIndex).Value Is Nothing Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ModeIDIndex).Value = 1
        End If

        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIDIndex).Value Is DBNull.Value Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIDIndex).Value = 1
        End If
        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIDIndex).Value Is Nothing Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIDIndex).Value = 1
        End If

        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIndex).Value Is DBNull.Value Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIndex).Value = 1
        End If
        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIndex).Value Is Nothing Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIndex).Value = 1
        End If


        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(TaxIDIndex).Value Is DBNull.Value Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(TaxIDIndex).Value = 1
        End If
        If Me.DialogJournalBSDataGridView.CurrentRow.Cells(TaxIDIndex).Value Is Nothing Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(TaxIDIndex).Value = 1
        End If

        If Me.DialogJournalBSDataGridView.CurrentRow.IsNewRow Then
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.JournalBSdgridProjectID.DisplayIndex).Value = 1
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(TaxAmtIndex).Value = 0
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = 0
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(AmtIndex).Value = 0
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIndex).Value = 1
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ReconIndex).Value = False
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.JournalBSdgridPackedVolume.DisplayIndex).Value = 0
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(Me.JournalBSdgridPackedWeight.DisplayIndex).Value = 0
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ModeIDIndex).Value = 1
            Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIDIndex).Value = 1


        End If


    End Sub

    Private Sub DialogJournalBSDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalBSDataGridView.CellContentClick

    End Sub

    Private Sub DialogJournalBSDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalBSDataGridView.CellLeave

        Try

            If FrmShown And Not FrmClosing Then

                If Me.DialogJournalBSDataGridView.IsCurrentCellInEditMode = True Then

                    If DialogJournalBSDataGridView.IsCurrentCellDirty Then
                        DialogJournalBSDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                    End If

                    MainMDI.StatusLabel.ForeColor = Color.Black
                    MainMDI.StatusLabel.Text = "Ready"

                    Dim ItmCodeIndex As Integer = Me.JournalBSDataGridItemCode.DisplayIndex
                    Dim ItmQuanIndex As Integer = Me.DialogJournalBSDataGridQuan.DisplayIndex
                    Dim ItmIDIndex As Integer = Me.DialogJournalBSDataGridItemID.DisplayIndex

                    Dim ProjIDIndex As Integer = Me.JournalBSdgridProjectID.DisplayIndex
                    Dim WeightIndex As Integer = Me.JournalBSdgridPackedWeight.DisplayIndex
                    Dim VolumeIndex As Integer = Me.JournalBSdgridPackedVolume.DisplayIndex
                    Dim BSIDIndex As Integer = Me.DialogJournalBSDataGridJournalBSID.DisplayIndex
                    Dim ModeIDIndex As Integer = Me.JournalBSdgridDeliveryModeID.DisplayIndex
                    Dim ActIndex As Integer = Me.dgvActivityID.DisplayIndex


                    Dim currRowIndx As Integer = Me.DialogJournalBSDataGridView.CurrentRow.Index

                    If Me.DialogJournalBSDataGridView.CurrentCell.ColumnIndex = ItmCodeIndex Then
                        Call SearchItemCode(, True, currRowIndx)
                    ElseIf Me.DialogJournalBSDataGridView.CurrentCell.ColumnIndex = ItmIDIndex Then
                        Call SearchItemCode(True, , currRowIndx)
                    End If

                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ProjIDIndex).Value Is DBNull.Value Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(ProjIDIndex).Value = 1
                    End If
                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ProjIDIndex).Value Is Nothing Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(ProjIDIndex).Value = 1
                    End If

                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(WeightIndex).Value Is DBNull.Value Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(WeightIndex).Value = 0
                    End If
                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(WeightIndex).Value Is Nothing Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(WeightIndex).Value = 0
                    End If
                    'If IsNumeric(Me.DialogJournalBSDataGridView.CurrentRow.Cells(WeightIndex).Value) Then
                    '    Me.DialogJournalBSDataGridView.CurrentRow.Cells(WeightIndex).Value = 0
                    'End If
                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(WeightIndex).Value < 0 Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(WeightIndex).Value = 0
                    End If

                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(VolumeIndex).Value Is DBNull.Value Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(VolumeIndex).Value = 0
                    End If
                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(VolumeIndex).Value Is Nothing Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(VolumeIndex).Value = 0
                    End If
                    'If Not IsNumeric(Me.DialogJournalBSDataGridView.CurrentRow.Cells(VolumeIndex).Value) Then
                    '    Me.DialogJournalBSDataGridView.CurrentRow.Cells(VolumeIndex).Value = 0
                    'End If
                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(VolumeIndex).Value < 0 Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(VolumeIndex).Value = 0
                    End If

                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value Is DBNull.Value Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value = 0
                    End If
                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value Is Nothing Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(BSIDIndex).Value = 0
                    End If
                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ModeIDIndex).Value Is DBNull.Value Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(ModeIDIndex).Value = 1
                    End If
                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ModeIDIndex).Value Is Nothing Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(ModeIDIndex).Value = 1
                    End If



                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIndex).Value Is DBNull.Value Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIndex).Value = 1
                    End If
                    If Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIndex).Value Is Nothing Then
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(ActIndex).Value = 1
                    End If


                    Dim RateIndex As Integer = Me.DialogJournalBSDataGridRate.DisplayIndex
                    Dim DescIndex As Integer = Me.DialogJournalBSDataGridDescription.DisplayIndex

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

                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = Cost
                        Me.DialogJournalBSDataGridView.CurrentRow.Cells(DescIndex).Value = PurchaseDesc

                        'If _TableID = 1 Then 'Customer
                        '    Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = SalePrice
                        '    If ItmTypID <> 6 Then Me.DialogJournalBSDataGridView.CurrentRow.Cells(DescIndex).Value = SaleDesc
                        'Else
                        '    Me.DialogJournalBSDataGridView.CurrentRow.Cells(RateIndex).Value = Cost
                        '    Me.DialogJournalBSDataGridView.CurrentRow.Cells(DescIndex).Value = PurchaseDesc
                        'End If

                    End If


                    Call GetTotals()

                End If

                ' Call GroupItems()

            End If

        Catch ex As Exception

        End Try

    End Sub

    Private Sub SearchItemCode(Optional ByVal isItemID As Boolean = False, Optional ByVal isItemCode As Boolean = False, Optional ByVal RowIndx As Integer = 0)

        Try


            Dim itmID = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridItemID.DisplayIndex, RowIndx).Value
            Dim itmCode As String = Me.DialogJournalBSDataGridView(Me.JournalBSDataGridItemCode.DisplayIndex, RowIndx).Value

            Dim count As Integer = 0

            Dim dr As OleDbDataReader
            If con.State = ConnectionState.Closed Then con.Open() 'Open connection
            Dim selItems As New OleDbCommand("SELECT ItemID, ItemCode FROM Items", con)
            dr = selItems.ExecuteReader()
            'check if there is an existing record

            Do While dr.Read()

                If itmCode Is Nothing Then itmCode = ""
                If itmCode.Length > 0 And isItemCode = True Then
                    If Not dr("ItemCode") Is DBNull.Value Then
                        If dr("ItemCode") = itmCode Then
                            itmID = dr("ItemID")
                            Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridItemID.DisplayIndex, RowIndx).Value = itmID
                            count += 1
                            Exit Do
                        End If
                    End If
                    If count = 0 Then
                        Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridItemID.DisplayIndex, RowIndx).Value = 0
                    End If
                End If

                If isItemID = True And itmID.ToString().Length > 0 Then
                    If dr("ItemID") = itmID Then
                        If dr("ItemCode") IsNot DBNull.Value Then
                            Dim myCode As String = dr("ItemCode")
                            Me.DialogJournalBSDataGridView(Me.JournalBSDataGridItemCode.DisplayIndex, RowIndx).Value = myCode
                            count += 1
                        End If
                        Exit Do
                    End If
                    If count = 0 Then
                        Me.DialogJournalBSDataGridView(Me.JournalBSDataGridItemCode.DisplayIndex, RowIndx).Value = ""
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

    Private Sub DialogJournalBSDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DialogJournalBSDataGridView.DataError

    End Sub

    Private Sub DialogJournalPLDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles DialogJournalPLDataGridView.CellBeginEdit


        MainMDI.StatusLabel.Text = "Ready"

        Dim TaxIDIndx As Integer = Me.DialogJournalPLDataGridTaxID.DisplayIndex
        Dim PLIDIndx As Integer = Me.DialogJournalPLDataGridJournalPLID.DisplayIndex
        Dim JIDIndx As Integer = Me.DialogJournalPLDataGridJournalID.DisplayIndex
        Dim DrCrIndx As Integer = Me.DialogJournalPLDataGridDrCrID.DisplayIndex
        Dim LUpdatedIndx As Integer = Me.DialogJournalPLDataGridLastUpdated.DisplayIndex

        Me.DialogJournalPLDataGridView.CurrentRow.Cells(JIDIndx).Value = 0
        Me.DialogJournalPLDataGridView.CurrentRow.Cells(DrCrIndx).Value = _JDCrDrID
        Me.DialogJournalPLDataGridView.CurrentRow.Cells(LUpdatedIndx).Value = Date.Now()

        If Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLIDIndx).Value Is DBNull.Value Then
            Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLIDIndx).Value = 0
        End If
        If Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLIDIndx).Value Is Nothing Then
            Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLIDIndx).Value = 0
        End If

        If Me.DialogJournalPLDataGridView.CurrentRow.Cells(TaxIDIndx).Value Is DBNull.Value Then
            Me.DialogJournalPLDataGridView.CurrentRow.Cells(TaxIDIndx).Value = 1
        End If
        If Me.DialogJournalPLDataGridView.CurrentRow.Cells(TaxIDIndx).Value Is Nothing Then
            Me.DialogJournalPLDataGridView.CurrentRow.Cells(TaxIDIndx).Value = 1
        End If

        If Me.DialogJournalPLDataGridView.CurrentRow.IsNewRow Then
            Me.DialogJournalPLDataGridView.CurrentRow.Cells(Me.JournalPLdgridProjectID.DisplayIndex).Value = 1
            Me.DialogJournalPLDataGridView.CurrentRow.Cells(Me.JournalPLdgridBasisID.DisplayIndex).Value = 1
            Me.DialogJournalPLDataGridView.CurrentRow.Cells(Me.dgvExpensesActivityID.DisplayIndex).Value = 1

        End If

        MainMDI.StatusLabel.ForeColor = Color.Black


    End Sub

    Private Sub DialogJournalPLDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalPLDataGridView.CellLeave

        If FrmShown And Not FrmClosing Then

            If Me.DialogJournalPLDataGridView.IsCurrentCellInEditMode = True Then

                If DialogJournalPLDataGridView.IsCurrentCellDirty Then
                    DialogJournalPLDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                End If

                Dim ProjectIDIndex As Integer = Me.JournalPLdgridProjectID.DisplayIndex
                Dim BasisIDIndex As Integer = Me.JournalPLdgridBasisID.DisplayIndex
                Dim DescIndex As Integer = Me.DialogJournalPLDataGridDescription.DisplayIndex
                Dim PLIDIndex As Integer = Me.DialogJournalPLDataGridJournalPLID.DisplayIndex
                Dim ActIndex As Integer = Me.dgvExpensesActivityID.DisplayIndex

                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(ProjectIDIndex).Value Is DBNull.Value Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(ProjectIDIndex).Value = 1
                End If
                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(ProjectIDIndex).Value Is Nothing Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(ProjectIDIndex).Value = 1
                End If

                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(BasisIDIndex).Value Is DBNull.Value Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(BasisIDIndex).Value = 1
                End If
                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(BasisIDIndex).Value Is Nothing Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(BasisIDIndex).Value = 1
                End If

                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(ActIndex).Value Is DBNull.Value Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(ActIndex).Value = 1
                End If
                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(ActIndex).Value Is Nothing Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(ActIndex).Value = 1
                End If



                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(DescIndex).Value Is DBNull.Value Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(DescIndex).Value = ""
                End If
                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(DescIndex).Value Is Nothing Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(DescIndex).Value = ""
                End If

                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLIDIndex).Value Is DBNull.Value Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLIDIndex).Value = 0
                End If
                If Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLIDIndex).Value Is Nothing Then
                    Me.DialogJournalPLDataGridView.CurrentRow.Cells(PLIDIndex).Value = 0
                End If

                Call GetTotals()

                Call AccountDescription()

                'Call FormatItemsTab(ItmsTab)
                'Call FormatExpTab(ExpTab)

                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Status"

            End If

        End If

    End Sub

    Private Sub DialogJournalPLDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DialogJournalPLDataGridView.DataError

    End Sub


    Private Sub GetTotals()

        'Call procedures
        Call ExpCalculate()
        If Me.ReconcileRadioButton.Checked = False Then Call ItemCalculate()
        Call BSTotal()
        Call PLTotal()

        TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
        Me.SpendTextBox.Text = TotalAmt

        If Me.IssueRadioButton.Checked Then
            Me.BalanceTextBox.Text = 0
            Me.BalReceivedTextBox.Text = 0
        Else
            Me.BalReceivedCheckBox.Checked = True
            Me.BalanceTextBox.Text = CDec(Me.EmpARBalTextBox.Text) - TotalAmt
            If CDec(Me.BalanceTextBox.Text) >= 0 Then
                Me.BalReceivedTextBox.Text = Me.BalanceTextBox.Text
                Me.BalReceivedCheckBox.Text = "Bal Recieved"
            Else
                Me.BalReceivedTextBox.Text = (CDec(Me.BalanceTextBox.Text) * -1)
                Me.BalReceivedCheckBox.Text = "Bal Refunded"
            End If
            Me.BalReceivedTextBox.Enabled = True
        End If

        FormatMe(Me.SpendTextBox)
        FormatMe(Me.BalanceTextBox)
        FormatMe(Me.BalReceivedTextBox)

    End Sub


    Private Sub PLTotal()

        ''This code loops in the datagridview and picks the 
        ''items ID, goes to the items Table, picks the related Account ID 
        ''and returns it back to the datagridview for before saving.

        Dim rowPLCount As Integer

        rowPLCount = Me.DialogJournalPLDataGridView.RowCount - 1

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

    End Sub

    Private Sub BSTotal()

        ''This code loops in the datagridview and picks the 
        ''items ID, goes to the items Table, picks the related Account ID 
        ''and returns it back to the datagridview for before saving.
        TotalAmt = 0

        Dim rowBSCount As Integer

        rowBSCount = Me.DialogJournalBSDataGridView.RowCount - 1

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

    End Sub

    Private Sub ItemCalculate()

        Dim rowCount As Integer
        rowCount = Me.DialogJournalBSDataGridView.RowCount - 1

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

        rowActCount = Me.DialogJournalPLDataGridView.RowCount - 1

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

    Private Sub MyTabControl_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyTabControl.SelectedIndexChanged

        Me.DialogJournalPLDataGridJournalPLID.Visible = False
        Me.DialogJournalBSDataGridJournalBSID.Visible = False

    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click

        MainMDI.StatusLabel.Text = "Ready"
        If ValidateValues() Then
            Dim rslt As DialogResult
            If CDec(Me.PettyCashAcBalTextBox.Text) < CoMinPettyCash Then
                rslt = MessageBox.Show("The Petty Cash balance is below the minimum (" & CoMinPettyCash & ")!" & vbCrLf & "Do you want to continue?", "Petty Cash Balance", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If rslt = Windows.Forms.DialogResult.No Then Exit Sub
            End If

            'Post
            'Check whether the Record has successfully saved

            Call CreatPettyCash()
            Call BSPLSaveDelete()

            Me.EmployeeComboBox.SelectedIndex = -1
            Me.EmployeeComboBox.Text = "-Select Church Leader-"
            Me.PettyCashAcComboBox.SelectedIndex = -1
            Me.PettyCashAcComboBox.Text = "-Select Account-"

            Me.PettyCashAcBalTextBox.Text = 0
            Me.EmpARBalTextBox.Text = 0
            Me.DialogJournalMemoTextBox.Text = ""
            Me.BalReceivedCheckBox.Checked = True
            FormatMe(Me.PettyCashAcBalTextBox)
            FormatMe(Me.EmpARBalTextBox)

            Me.DialogJournalPLBindingsource.DataSource = myGetData("SELECT * FROM JournalPLPettyCash WHERE EmployeeID = " & 0)
            Me.DialogJournalBSBindingsource.DataSource = myGetData("SELECT * FROM JournalBSPettyCash WHERE EmployeeID = " & 0)
            Call GetTotals()
            'MessageBox.Show("Transaction successfully updated.", "Petty Cash", MessageBoxButtons.OK, MessageBoxIcon.Information)

            'Me.Close()

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub


    Private Function ValidateValues() As Boolean

        Dim Valid As Boolean = True

        If Me.IssueRadioButton.Checked Then

            If Me.EmployeeComboBox.SelectedIndex = -1 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No Employee Selected"
                Me.EmployeeComboBox.Focus()
                Valid = False
                Return Valid

            ElseIf Me.PettyCashAcComboBox.SelectedIndex = -1 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No Petty Cash Account Selected"
                Me.PettyCashAcComboBox.Focus()
                Valid = False
                Return Valid

            ElseIf CDec(Me.PettyCashAcBalTextBox.Text) = 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No Petty Cash Balance available to issue"
                Me.PettyCashAcBalTextBox.Focus()
                Valid = False
                Return Valid

            ElseIf Me.IssueRadioButton.Checked And CDec(Me.SpendTextBox.Text) = 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "The Amount to issue should be greater than zero"
                Me.DialogJournalBSDataGridView.Focus()
                Valid = False
                Return Valid
            End If

        Else

            'If CDec(EmpARBalTextBox.Text) <= 0 Then
            '    System.Console.Beep()
            '    MainMDI.MainStatusLabel.Text = "No Petty cash issued to the selected Employee"
            '    Valid = False
            '    Return Valid
            'End If

            Dim rws As Integer = Me.DialogJournalBSDataGridView.RowCount - 1
            Dim i As Integer = 0

            Dim RateIndex As Integer = Me.DialogJournalBSDataGridRate.DisplayIndex
            Dim QuanIndex As Integer = Me.DialogJournalBSDataGridQuan.DisplayIndex
            Dim ItmIDIndex As Integer = Me.DialogJournalBSDataGridItemID.DisplayIndex

            Do While i < rws
                If Me.DialogJournalBSDataGridView(ItmIDIndex, i).Value Is DBNull.Value Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Item to continue (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.DialogJournalBSDataGridView(ItmIDIndex, i).Value Is Nothing Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Item to continue (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.DialogJournalBSDataGridView(QuanIndex, i).Value Is DBNull.Value Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify quantity (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.DialogJournalBSDataGridView(QuanIndex, i).Value Is Nothing Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify quantity (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.DialogJournalBSDataGridView(QuanIndex, i).Value = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify quantity (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.DialogJournalBSDataGridView(RateIndex, i).Value Is DBNull.Value Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify rate (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.DialogJournalBSDataGridView(RateIndex, i).Value Is Nothing Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify rate (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.DialogJournalBSDataGridView(RateIndex, i).Value = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify rate (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                End If
                i += 1
            Loop

        End If
        Return Valid
    End Function


    Private Sub CreatPettyCash()

        'Journal Declarations
        Dim isNew As Boolean = True
        Dim myJID As Integer
        Dim dtd As Date = Date.Today()
        Dim dtdDue As Date = Date.Today()

        Dim jNo As String = "Ref"
        Dim PONo As String = ""
        Dim chqNo As String = ""
        Dim ttpID As Integer = 28
        Dim actID As Integer = 11
        Dim mainActID As Integer = 0
        Dim undepGp As Boolean = False
        Dim depTo As Boolean = True
        Dim depToID As Integer = 0
        Dim DrCrID As Integer = 1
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
        Dim tblName As String = "Employee"
        Dim clsID As Integer = 1
        Dim pymthID As Integer = 1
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
        Dim refund As Boolean = True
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
        Dim isForeign As Boolean = False
        Dim Memos As String = "Petty Cash"
        Dim ActivityID As Integer = 1
        Dim MinistryID As Integer = 0

        'BS
        Dim myBSID As Integer = 0
        Dim jID As Integer = 0
        'Dim itemID As Integer = 38 '
        Dim desc As String = ""
        Dim quan As Double = 0.0
        ' Dim rate As Double = 0.0
        Dim amt As Double = 0.0
        Dim taxID As Integer = 1
        Dim taxAmt As Double = 0.0
        Dim ItmactID As Integer = 48 '


        'ActPost
        Dim jBSID As Integer = 0
        Dim jPLID As Integer = 0
        Dim dated As Date = Date.Today()
        Dim PostactID As Integer = 0

        Dim InvNewID As Integer = 0
        Dim PayNewID As Integer = 0
        Dim RefNo As String = ""
        Dim InvNo As String = ""

        jNo = "PC "
        ttpID = 28
        tblID = 2 'Employee
        actID = 11
        depToID = 0

        If Me.IssueRadioButton.Checked Then

        Else

        End If

        suppID = ValDepartmentID 'GetCurrentEmployeeID()
        custID = 0
        nameID = suppID

        address = ""

        memo = Me.DialogJournalMemoTextBox.Text

        If memo = "" Then
            memo = desc
        End If
        cusMsg = desc

        tblName = "Employee"

        amtdue = 0

        paid = False
        dtd = Date.Today()
        active = True

        FCurrencyID = CoHomeCurrID
        ExRate = 1.0
        Curr = FCurrencyID
        ExchRate = ExRate

        Dim PettyCashAc As Integer = GetCurrentAccountID()

        dtd = Me.DialogJournalDatedDateTimePicker.Value.Date
        lldID = GetCurrentEmployeeID()
        Dim mEmpID As Integer = GetCurrentEmployeeID()
        clsID = GetCurrentClassID()


        dtdDue = Me.DateDueDateTimePicker.Value.Date
        If Me.IssueRadioButton.Checked Then 'Issue Petty Cash

            tAmt = CDec(SpendTextBox.Text)
            desc = "Petty Cash issue - " & Me.DialogJournalMemoTextBox.Text

            Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtdDue, 0)

            Dim m_TypedDataSet As New TypedDataset
            m_TypedDataSet = New TypedDataset
            myJID = m_TypedDataSet.GetJournalNewID

            jNo = TransactionSerialGen(myJID, ttpID)
            jBSID = 0
            jPLID = 0
            InvNo = jNo

            'Debit Employee AR
            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd.Date, ttpID, 11, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)

            'Credit Petty Cash
            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd.Date, ttpID, PettyCashAc, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)



        Else 'Return Receipts

            Dim myBalRec As Double = 0
            Dim myBalRef As Double = 0

            If Me.BalReceivedCheckBox.Checked Then
                If CDec(Me.BalanceTextBox.Text) >= 0 Then
                    myBalRec = Me.BalReceivedTextBox.Text
                Else
                    myBalRef = Me.BalReceivedTextBox.Text
                End If
            End If

            Dim MyTotalSpent As Double = myBalRec + (CDec(Me.SpendTextBox.Text))

            tAmt = MyTotalSpent 'CDec(Me.EmpARBalTextBox.Text)
            desc = "Petty Cash Returned"
            ttpID = 28

            If MyTotalSpent = 0 And myBalRef > 0 Then
                tAmt = myBalRef
            End If

            If myBalRec > 0 Or myBalRef > 0 Then

            End If

            'Call SaveJournal(isNew, 0, dtd.Date, Date.Today(), jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, False, refunded, reconciled, opening, posted, active, FYclose, True, ConvJID, Conv, ExchRate, Curr, isForeign, False, 0, , 0)

            'If con.State = ConnectionState.Open Then con.Close()
            'myJID = GetMyTableNewID("JournalID", "Journal")
            'If con.State = ConnectionState.Open Then con.Close()

            'jNo = TransactionSerialGen(myJID, ttpID)
            'jBSID = 0
            'jPLID = 0
            'InvNo = jNo

            'If con.State = ConnectionState.Open Then con.Close()

            If myBalRec > 0 Then

                Dim empAmt As Double = tAmt
                If CDec(Me.BalanceTextBox.Text) < 0 Then
                    empAmt = tAmt + CDec(Me.BalanceTextBox.Text)
                End If

                tAmt = myBalRec
                desc = "Unused Petty Cash"
                memo = desc

                Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtdDue, 0)

                If con.State = ConnectionState.Open Then con.Close()
                myJID = GetMyTableNewID("JournalID", "Journal")
                If con.State = ConnectionState.Open Then con.Close()

                jNo = TransactionSerialGen(myJID, ttpID)
                jBSID = 0
                jPLID = 0
                InvNo = jNo

                If con.State = ConnectionState.Open Then con.Close()


                'Credit Employee AR
                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd.Date, ttpID, 11, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)


                'Debit Petty Cash
                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd.Date, ttpID, PettyCashAc, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)



                'If CDec(Me.BalanceTextBox.Text) < 0 Then
                '    Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, 11, 2, (CDec(Me.BalanceTextBox.Text) * -1), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)
                'End If

            End If


            If myBalRef > 0 Then 'Needs to be refunded (Overspent)

                tAmt = myBalRec
                desc = "Over-spend petty cash"
                memo = desc

                Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtdDue, 0)

                If con.State = ConnectionState.Open Then con.Close()
                myJID = GetMyTableNewID("JournalID", "Journal")
                If con.State = ConnectionState.Open Then con.Close()

                jNo = TransactionSerialGen(myJID, ttpID)
                jBSID = 0
                jPLID = 0
                InvNo = jNo

                If con.State = ConnectionState.Open Then con.Close()

                'Debit Employee AR
                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd.Date, ttpID, 11, 1, myBalRef, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)



                'Credit Petty Cash
                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd.Date, ttpID, PettyCashAc, 2, myBalRef, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)



            End If


            'If myBalRef=0 and myBalRec< Then


            'The Amount spend
            Dim PLRwCount As Integer = DialogJournalPLDataGridView.RowCount - 1
            Dim RwCount As Integer = DialogJournalBSDataGridView.RowCount - 1
            tAmt = CDec(Me.SpendTextBox.Text)

            RwCount = 0 'No ItemsGrid

            If RwCount Or PLRwCount > 0 And tAmt > 0 Then

                desc = "Petty Cash Returned (Direct Expense) - " & Me.DialogJournalMemoTextBox.Text

                ttpID = 14

                If con.State = ConnectionState.Open Then con.Close()
                cusMsg = desc
                memo = desc


                Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, 11, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtdDue, 0)

                If con.State = ConnectionState.Open Then con.Close()
                myJID = GetMyTableNewID("JournalID", "Journal")

                jNo = TransactionSerialGen(myJID, ttpID)
                jBSID = 0
                jPLID = 0
                InvNo = jNo

                If con.State = ConnectionState.Open Then con.Close()

                'Post Main''Changed to 11
                '
                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd.Date, ttpID, 11, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)




                Dim i As Integer = 0
                jPLID = 0
                Do While i < RwCount

                    taxAmt = 0.0
                    taxID = 1

                    Dim ItemID As Integer = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridItemID.DisplayIndex, i).Value
                    Dim Quantity As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridQuan.DisplayIndex, i).Value
                    Dim Rate As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridRate.DisplayIndex, i).Value
                    desc = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridDescription.DisplayIndex, i).Value
                    amt = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridAmount.DisplayIndex, i).Value
                    taxID = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxID.DisplayIndex, i).Value
                    taxAmt = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxAmt.DisplayIndex, i).Value

                    Dim ItmTypID As Integer = 0
                    Dim StockInHID As Integer = 0
                    Dim StockInTrsID As Integer = 0
                    Dim COGSID As Integer = 0
                    Dim IncomeAcID As Integer = 0
                    Dim AssetAcID As Integer = 0
                    Dim MyItemName As String = ""

                    If con.State = ConnectionState.Closed Then con.Open()
                    Dim dr As OleDbDataReader
                    Dim Rows As New OleDbCommand
                    Dim str As String = "SELECT * FROM Items WHERE ItemID = " & ItemID
                    Rows.CommandText = str
                    Rows.Connection = con
                    dr = Rows.ExecuteReader()

                    Do While dr.Read()
                        If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
                        If Not dr("StockInHandID") Is DBNull.Value Then StockInHID = dr("StockInHandID")
                        If Not dr("StockInTransID") Is DBNull.Value Then StockInTrsID = dr("StockInTransID")
                        If Not dr("COGSAcID") Is DBNull.Value Then COGSID = dr("COGSAcID")
                        If Not dr("IncAcID") Is DBNull.Value Then IncomeAcID = dr("IncAcID")
                        If Not dr("AssetAcID") Is DBNull.Value Then AssetAcID = dr("AssetAcID")
                        If Not dr("ItemName") Is DBNull.Value Then MyItemName = dr("ItemName")
                        Exit Do
                    Loop

                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                    If con.State = ConnectionState.Open Then con.Close()

                    'Save Details
                    SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Rate, amt, taxID, taxAmt, IncomeAcID, 2, False, Date.Today(), ttpID)

                    If con.State = ConnectionState.Open Then con.Close()
                    jBSID = GetMyTableNewID("JournalBSID", "JournalBS")
                    If con.State = ConnectionState.Open Then con.Close()

                    If ItmTypID = 1 Or ItmTypID = 4 Then 'Services or Other Charge
                        ''Post Details
                        'Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, IncomeAcID, 1, amt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False)

                    ElseIf ItmTypID = 2 Then 'Stock Items

                    End If

                    'Dr Stock in Hand
                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd.Date, ttpID, StockInHID, 1, (amt + taxAmt), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

                    If con.State = ConnectionState.Open Then con.Close()

                    'Call ItemsValuation(ItemID, Quantity, Rate, 30, isNew, jBSID, dtd, myJID, 0, jBSID, 0, desc, jNo, Date.Today(), ttpID, nameID, tblID, tblName)

                    Call ItemsValuation(ItemID, Quantity, Rate, 14, isNew, jBSID, dtd.Date, myJID, jBSID, 0, 0, desc, False)

                    i += 1
                Loop

                i = 0
                jBSID = 0

                RwCount = DialogJournalPLDataGridView.RowCount - 1
                Do While i < RwCount

                    taxAmt = 0.0
                    taxID = 1
                    Dim BasisID As Integer = Me.DialogJournalPLDataGridView(Me.JournalPLdgridBasisID.DisplayIndex, i).Value
                    desc = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridDescription.DisplayIndex, i).Value
                    amt = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAmount.DisplayIndex, i).Value
                    taxID = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxID.DisplayIndex, i).Value
                    taxAmt = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxAmt.DisplayIndex, i).Value
                    actID = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAccountID.DisplayIndex, i).Value

                    Call SaveJournalPL(isNew, 0, myJID, desc, amt, taxID, taxAmt, actID, 1, False, ttpID, 1)

                    If con.State = ConnectionState.Open Then con.Close()
                    jPLID = GetMyTableNewID("JournalPLID", "JournalPL")
                    If con.State = ConnectionState.Open Then con.Close()

                    'Dr Stock in Hand
                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd.Date, ttpID, actID, 1, (amt + taxAmt), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)



                    i += 1

                Loop

                'Remaining Balance
                If CDec(Me.BalanceTextBox.Text) > 0 Then 'Return the balance to the Petty Cash

                    '
                ElseIf CDec(Me.BalanceTextBox.Text) < 0 Then 'Refund the Employee

                    '
                End If

                Dim valClassID As Integer = GetCurrentClassID()
                ''
                If Me.BalReceivedCheckBox.Checked Then
                    If ReconcileRadioButton.Checked Then

                        suppID = ValDepartmentID 'GetCurrentEmployeeID()

                        jNo = "Conference Fund Remittance "
                        ttpID = 14
                        tblID = 2 'Company
                        actID = GetCurrentAccountID()
                        ActivityID = 1

                        nameID = suppID
                        custID = 0
                        address = ""
                        memo = Me.DialogJournalMemoTextBox.Text
                        desc = memo

                        tblName = JournTableName

                        ItmactID = 52 'Ministry Expense

                        cusMsg = memo
                        quan = 1
                        actID = valClassID


                        Rate = TotalAmt
                        amt = TotalAmt
                        tAmt = amt
                        amtdue = 0.0

                        paid = False
                        'ExchRate = ExRate
                        'Curr = FCurrencyID
                        dtd = Me.DialogJournalDatedDateTimePicker.Value.Date

                        active = True

                        ConvJID = myJID 'Passed JID

                        'check not to post journal if Pay groupbox is disabled

                        Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, valClassID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, 0, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr)

                        If con.State = ConnectionState.Open Then con.Close()
                        myJID = GetMyTableNewID("JournalID", "Journal")
                        If con.State = ConnectionState.Open Then con.Close()

                        jNo = TransactionSerialGen(myJID, ttpID)
                        jBSID = 0
                        jPLID = 0
                        InvNo = jNo

                        'Cr Bank|Operarions Generaal Account 'Number 2
                        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, 2, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)



                        ' draw liabili
                        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, valClassID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, mEmpID)




                        If con.State = ConnectionState.Open Then con.Close()

                        Dim mPID As Integer = GetCurrentRequisitionID()

                        Dim kp As Integer = UpdateFieldVal("POItemsRequest", "PORequestID", mPID, "Issued = " & True)

                    End If
                Else 'Employee Doest Submit All
                End If

            End If

        End If

    End Sub
    Dim _ClassofTrans As Integer
    Dim Classcount As Integer

    Public Property ClassofTrans() As Integer
        Get
            Return _ClassofTrans
        End Get
        Set(ByVal value As Integer)
            _ClassofTrans = value
        End Set
    End Property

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
            ' Str = "SELECT  * FROM Accounts WHERE AccountTypeID  = 5 And SubAccount = True ORDER BY Account ASC"
            Str = "SELECT  * FROM Accounts WHERE AccountTypeID  = 5 ORDER BY Account ASC"

            rows.CommandText = Str
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""


                If Not dr("AccountID") Is DBNull.Value Then MyID = dr("AccountID")
                If Not dr("Account") Is DBNull.Value Then Nam = dr("Account")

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
                Me.ClassIDComboBox.SelectedIndex = -1
                Me.ClassIDComboBox.Text = "-Select Trust Fund-"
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

    Private Sub LoadRequisitionList(Optional ByVal isEmpID As Integer = 0)

        Dim item As ListItem 'this is a class file
        Classcount = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.RequestNoIDComboBox.Items.Count > 0 Then Me.RequestNoIDComboBox.Items.Clear()
            Me.RequestNoIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand

            Dim Str As String = "SELECT ClassID, ClassOfTrans FROM ClassOfTrans"
            Str = "SELECT  * FROM POItemsRequest WHERE POCreated  = True And Issued = False" 'Ordered = Accounted for Returned | Issued = PettyCash Issued | Approved is normal Approval

            If isEmpID > 0 Then Str = "SELECT  * FROM POItemsRequest WHERE POCreated  = True And Issued = False And EmployeeID = " & isEmpID 'Ordered = Accounted for Returned | Issued = PettyCash Issued | Approved is normal Approval

            rows.CommandText = Str
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""


                If Not dr("PORequestID") Is DBNull.Value Then MyID = dr("PORequestID")
                If Not dr("PONumber") Is DBNull.Value Then Nam = dr("PONumber")

                item = New ListItem(Nam, MyID)
                Classcount += 1
                If MyID = _ClassofTrans Then selIndex = Classcount
                Me.RequestNoIDComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            'Me.RequestNoIDComboBox.Items.Add("   - - -   ")
            'Me.RequestNoIDComboBox.Items.Add("Add a new Class...")
            Me.RequestNoIDComboBox.EndUpdate()

            If _ClassofTrans > 0 Then
                Me.RequestNoIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.RequestNoIDComboBox.SelectedIndex = -1
                Me.RequestNoIDComboBox.Text = "-Select Requisition No-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load RequsitionNumber", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentRequisitionID() As Integer
        If Me.RequestNoIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.RequestNoIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub PostExpenseLiability()

        'Now affect the bank

    End Sub

    'Private Sub CreatPettyCash1()

    '    'Journal Declarations
    '    Dim isNew As Boolean = True
    '    Dim myJID As Integer
    '    Dim dtd As Date = Date.Today()
    '    Dim jNo As String = "Ref"
    '    Dim PONo As String = ""
    '    Dim chqNo As String = ""
    '    Dim ttpID As Integer = 30
    '    Dim actID As Integer = 11
    '    Dim mainActID As Integer = 0
    '    Dim undepGp As Boolean = False
    '    Dim depTo As Boolean = True
    '    Dim depToID As Integer = 0
    '    Dim DrCrID As Integer = 1
    '    Dim tAmt As Double = 0.0
    '    Dim suppID As Integer = 0
    '    Dim custID As Integer = 0
    '    Dim tenID As Integer = 0
    '    Dim lldID As Integer = 0
    '    Dim amtpd As Double = 0.0
    '    Dim bal As Double = 0.0
    '    Dim amtdue As Double = 0.0
    '    Dim credits As Double = 0.0
    '    Dim pymt As Double = 0.0
    '    Dim nameID As Integer = 0
    '    Dim tblID As Integer = 2
    '    Dim tblName As String = "Employee"
    '    Dim clsID As Integer = 1
    '    Dim pymthID As Integer = 1
    '    Dim address As String = ""
    '    Dim memo As String = ""
    '    Dim cusMsg As String = ""
    '    Dim billRcd As Boolean = False
    '    Dim billed As Boolean = False
    '    Dim credit As Boolean = False
    '    Dim incVAT As Boolean = False
    '    Dim toPrint As Boolean = False
    '    Dim unDep As Boolean = False
    '    Dim delvd As Boolean = True
    '    Dim paid As Boolean = False
    '    Dim void As Boolean = False
    '    Dim refund As Boolean = True
    '    Dim refunded As Boolean = False
    '    Dim reconciled As Boolean = False
    '    Dim opening As Boolean = False
    '    Dim posted As Boolean = True
    '    Dim active As Boolean = True
    '    Dim FYclose As Boolean = False
    '    Dim ConvJID As Integer = 0
    '    Dim Conv As Boolean = False
    '    Dim ExchRate As Double = 1.0
    '    Dim linkedto As Integer = 0
    '    Dim Curr As Integer = CoHomeCurrID
    '    Dim isForeign As Boolean = False
    '    Dim Memos As String = "Petty Cash"

    '    'BS
    '    Dim myBSID As Integer = 0
    '    Dim jID As Integer = 0
    '    'Dim itemID As Integer = 38 '
    '    Dim desc As String = ""
    '    Dim quan As Double = 0.0
    '    ' Dim rate As Double = 0.0
    '    Dim amt As Double = 0.0
    '    Dim taxID As Integer = 1
    '    Dim taxAmt As Double = 0.0
    '    Dim ItmactID As Integer = 48 '


    '    'ActPost
    '    Dim jBSID As Integer = 0
    '    Dim jPLID As Integer = 0
    '    Dim dated As Date = Date.Today()
    '    Dim PostactID As Integer = 0

    '    Dim InvNewID As Integer = 0
    '    Dim PayNewID As Integer = 0
    '    Dim RefNo As String = ""
    '    Dim InvNo As String = ""

    '    jNo = "PC "
    '    ttpID = 28
    '    tblID = 2 'Employee
    '    actID = 11
    '    depToID = 0

    '    If Me.IssueRadioButton.Checked Then

    '    Else

    '    End If

    '    suppID = GetCurrentEmployeeID()
    '    custID = 0
    '    nameID = suppID

    '    address = ""

    '    memo = Me.DialogJournalMemoTextBox.Text

    '    If memo = "" Then
    '        memo = desc
    '    End If
    '    cusMsg = desc

    '    tblName = "Employee"

    '    amtdue = 0

    '    paid = False
    '    dtd = Date.Today()
    '    active = True

    '    FCurrencyID = CoHomeCurrID
    '    ExRate = 1.0
    '    Curr = FCurrencyID
    '    ExchRate = ExRate

    '    Dim PettyCashAc As Integer = GetCurrentAccountID()

    '    If Me.IssueRadioButton.Checked Then 'Issue Petty Cash

    '        tAmt = CDec(SpendTextBox.Text)
    '        desc = "Petty Cash issue"

    '        Call SaveJournal(isNew, 0, dtd.Date, Date.Today(), jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, False, refunded, reconciled, opening, posted, active, FYclose, True, ConvJID, Conv, ExchRate, Curr, isForeign, False, 0, , 0)

    '        Dim m_TypedDataSet As New TypedDataset
    '        m_TypedDataSet = New TypedDataset
    '        myJID = m_TypedDataSet.GetJournalNewID

    '        jNo = TransactionSerialGen(myJID, ttpID)
    '        jBSID = 0
    '        jPLID = 0
    '        InvNo = jNo

    '        'Debit Employee AR
    '        Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, 11, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '        'Credit Petty Cash
    '        Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, PettyCashAc, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)



    '    Else 'Return Receipts

    '        Dim myBalRec As Double = 0
    '        Dim myBalRef As Double = 0

    '        If Me.BalReceivedCheckBox.Checked Then
    '            If CDec(Me.BalanceTextBox.Text) >= 0 Then
    '                myBalRec = Me.BalReceivedTextBox.Text
    '            Else
    '                myBalRef = Me.BalReceivedTextBox.Text
    '            End If
    '        End If

    '        Dim MyTotalSpent As Double = myBalRec + (CDec(Me.SpendTextBox.Text))

    '        tAmt = MyTotalSpent 'CDec(Me.EmpARBalTextBox.Text)
    '        desc = "Petty Cash Returned"
    '        ttpID = 28

    '        If MyTotalSpent = 0 And myBalRef > 0 Then
    '            tAmt = myBalRef
    '        End If

    '        Call SaveJournal(isNew, 0, dtd.Date, Date.Today(), jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, False, refunded, reconciled, opening, posted, active, FYclose, True, ConvJID, Conv, ExchRate, Curr, isForeign, False, 0, , 0)

    '        If con.State = ConnectionState.Open Then con.Close()
    '        myJID = GetMyTableNewID("JournalID", "Journal")
    '        If con.State = ConnectionState.Open Then con.Close()

    '        jNo = TransactionSerialGen(myJID, ttpID)
    '        jBSID = 0
    '        jPLID = 0
    '        InvNo = jNo

    '        If con.State = ConnectionState.Open Then con.Close()

    '        If MyTotalSpent > 0 Then

    '            Dim empAmt As Double = tAmt
    '            If CDec(Me.BalanceTextBox.Text) < 0 Then
    '                empAmt = tAmt + CDec(Me.BalanceTextBox.Text)
    '            End If

    '            'Credit Employee AR
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, 11, 2, empAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)


    '            'Debit Petty Cash
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, PettyCashAc, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, 0)

    '            If CDec(Me.BalanceTextBox.Text) < 0 Then
    '                Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, 11, 2, (CDec(Me.BalanceTextBox.Text) * -1), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)
    '            End If

    '        End If


    '        If myBalRef > 0 Then 'Needs to be refunded (Overspent)

    '            'Debit Employee AR
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, 11, 1, myBalRef, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '            'Credit Petty Cash
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, PettyCashAc, 2, myBalRef, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, 0)

    '        End If


    '        'If myBalRef=0 and myBalRec< Then


    '        'The Amount spend
    '        tAmt = CDec(Me.SpendTextBox.Text)
    '        desc = "Petty Cash Returned (Cash Purchase)"
    '        ttpID = 14

    '        If con.State = ConnectionState.Open Then con.Close()

    '        Call SaveJournal(isNew, 0, dtd.Date, Date.Today(), jNo, PONo, chqNo, ttpID, PettyCashAc, undepGp, depTo, PettyCashAc, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, True, ConvJID, Conv, ExchRate, Curr, isForeign, False, 0, , 0)


    '        If con.State = ConnectionState.Open Then con.Close()
    '        myJID = GetMyTableNewID("JournalID", "Journal")

    '        jNo = TransactionSerialGen(myJID, ttpID)
    '        jBSID = 0
    '        jPLID = 0
    '        InvNo = jNo

    '        If con.State = ConnectionState.Open Then con.Close()

    '        'Post Main''Changed to 11
    '        '
    '        Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, PettyCashAc, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)


    '        Dim RwCount As Integer = DialogJournalBSDataGridView.RowCount - 1
    '        Dim i As Integer = 0
    '        jPLID = 0
    '        Do While i < RwCount

    '            taxAmt = 0.0
    '            taxID = 1

    '            Dim ItemID As Integer = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridItemID.DisplayIndex, i).Value
    '            Dim Quantity As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridQuan.DisplayIndex, i).Value
    '            Dim Rate As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridRate.DisplayIndex, i).Value
    '            desc = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridDescription.DisplayIndex, i).Value
    '            amt = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridAmount.DisplayIndex, i).Value
    '            taxID = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxID.DisplayIndex, i).Value
    '            taxAmt = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxAmt.DisplayIndex, i).Value

    '            Dim ItmTypID As Integer = 0
    '            Dim StockInHID As Integer = 0
    '            Dim StockInTrsID As Integer = 0
    '            Dim COGSID As Integer = 0
    '            Dim IncomeAcID As Integer = 0
    '            Dim AssetAcID As Integer = 0
    '            Dim MyItemName As String = ""

    '            If con.State = ConnectionState.Closed Then con.Open()
    '            Dim dr As OleDbDataReader
    '            Dim Rows As New OleDbCommand
    '            Dim str As String = "SELECT * FROM Items WHERE ItemID = " & ItemID
    '            Rows.CommandText = str
    '            Rows.Connection = con
    '            dr = Rows.ExecuteReader()

    '            Do While dr.Read()
    '                If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
    '                If Not dr("StockInHandID") Is DBNull.Value Then StockInHID = dr("StockInHandID")
    '                If Not dr("StockInTransID") Is DBNull.Value Then StockInTrsID = dr("StockInTransID")
    '                If Not dr("COGSAcID") Is DBNull.Value Then COGSID = dr("COGSAcID")
    '                If Not dr("IncAcID") Is DBNull.Value Then IncomeAcID = dr("IncAcID")
    '                If Not dr("AssetAcID") Is DBNull.Value Then AssetAcID = dr("AssetAcID")
    '                If Not dr("ItemName") Is DBNull.Value Then MyItemName = dr("ItemName")
    '                Exit Do
    '            Loop

    '            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
    '            If con.State = ConnectionState.Open Then con.Close()

    '            'Save Details
    '            SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Rate, amt, taxID, taxAmt, IncomeAcID, 2, False, Date.Today())

    '            If con.State = ConnectionState.Open Then con.Close()
    '            jBSID = GetMyTableNewID("JournalBSID", "JournalBS")
    '            If con.State = ConnectionState.Open Then con.Close()

    '            If ItmTypID = 1 Or ItmTypID = 4 Then 'Services or Other Charge
    '                ''Post Details
    '                'Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, IncomeAcID, 1, amt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False)

    '            ElseIf ItmTypID = 2 Then 'Stock Items

    '            End If

    '            'Dr Stock in Hand
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, StockInHID, 1, (amt + taxAmt), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '            If con.State = ConnectionState.Open Then con.Close()

    '            Call ItemsValuation(ItemID, Quantity, Rate, 30, isNew, jBSID, dtd, myJID, 0, jBSID, 0, desc, jNo, Date.Today(), ttpID, nameID, tblID, tblName)

    '            i += 1
    '        Loop

    '        i = 0
    '        jBSID = 0

    '        RwCount = DialogJournalPLDataGridView.RowCount - 1
    '        Do While i < RwCount

    '            taxAmt = 0.0
    '            taxID = 1
    '            Dim BasisID As Integer = Me.DialogJournalPLDataGridView(Me.JournalPLdgridBasisID.DisplayIndex, i).Value
    '            desc = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridDescription.DisplayIndex, i).Value
    '            amt = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAmount.DisplayIndex, i).Value
    '            taxID = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxID.DisplayIndex, i).Value
    '            taxAmt = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxAmt.DisplayIndex, i).Value
    '            actID = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAccountID.DisplayIndex, i).Value

    '            Call SaveJournalPL(isNew, 0, myJID, desc, amt, taxID, taxAmt, actID, 1, False, BasisID)

    '            If con.State = ConnectionState.Open Then con.Close()
    '            jPLID = GetMyTableNewID("JournalPLID", "JournalPL")
    '            If con.State = ConnectionState.Open Then con.Close()

    '            'Dr Stock in Hand
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, (amt + taxAmt), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '            i += 1

    '        Loop

    '        'Remaining Balance
    '        If CDec(Me.BalanceTextBox.Text) > 0 Then 'Return the balance to the Petty Cash

    '            '
    '        ElseIf CDec(Me.BalanceTextBox.Text) < 0 Then 'Refund the Employee

    '            '
    '        End If


    '        ''
    '        If Me.BalReceivedCheckBox.Checked Then
    '        Else 'Employee Doest Submit All
    '        End If


    '    End If

    'End Sub


    'Private Sub CreatPettyCashVeryOLD()

    '    'Journal Declarations
    '    Dim isNew As Boolean = True
    '    Dim myJID As Integer
    '    Dim dtd As Date = Date.Today()
    '    Dim jNo As String = "Ref"
    '    Dim PONo As String = ""
    '    Dim chqNo As String = ""
    '    Dim ttpID As Integer = 30
    '    Dim actID As Integer = 11
    '    Dim mainActID As Integer = 0
    '    Dim undepGp As Boolean = False
    '    Dim depTo As Boolean = True
    '    Dim depToID As Integer = 0
    '    Dim DrCrID As Integer = 1
    '    Dim tAmt As Double = 0.0
    '    Dim suppID As Integer = 0
    '    Dim custID As Integer = 0
    '    Dim tenID As Integer = 0
    '    Dim lldID As Integer = 0
    '    Dim amtpd As Double = 0.0
    '    Dim bal As Double = 0.0
    '    Dim amtdue As Double = 0.0
    '    Dim credits As Double = 0.0
    '    Dim pymt As Double = 0.0
    '    Dim nameID As Integer = 0
    '    Dim tblID As Integer = 2
    '    Dim tblName As String = "Employee"
    '    Dim clsID As Integer = 1
    '    Dim pymthID As Integer = 1
    '    Dim address As String = ""
    '    Dim memo As String = ""
    '    Dim cusMsg As String = ""
    '    Dim billRcd As Boolean = False
    '    Dim billed As Boolean = False
    '    Dim credit As Boolean = False
    '    Dim incVAT As Boolean = False
    '    Dim toPrint As Boolean = False
    '    Dim unDep As Boolean = False
    '    Dim delvd As Boolean = True
    '    Dim paid As Boolean = False
    '    Dim void As Boolean = False
    '    Dim refund As Boolean = True
    '    Dim refunded As Boolean = False
    '    Dim reconciled As Boolean = False
    '    Dim opening As Boolean = False
    '    Dim posted As Boolean = True
    '    Dim active As Boolean = True
    '    Dim FYclose As Boolean = False
    '    Dim ConvJID As Integer = 0
    '    Dim Conv As Boolean = False
    '    Dim ExchRate As Double = 1.0
    '    Dim linkedto As Integer = 0
    '    Dim Curr As Integer = CoHomeCurrID
    '    Dim isForeign As Boolean = False
    '    Dim Memos As String = "Petty Cash"

    '    'BS
    '    Dim myBSID As Integer = 0
    '    Dim jID As Integer = 0
    '    'Dim itemID As Integer = 38 '
    '    Dim desc As String = ""
    '    Dim quan As Double = 0.0
    '    ' Dim rate As Double = 0.0
    '    Dim amt As Double = 0.0
    '    Dim taxID As Integer = 1
    '    Dim taxAmt As Double = 0.0
    '    Dim ItmactID As Integer = 48 '


    '    'ActPost
    '    Dim jBSID As Integer = 0
    '    Dim jPLID As Integer = 0
    '    Dim dated As Date = Date.Today()
    '    Dim PostactID As Integer = 0

    '    Dim InvNewID As Integer = 0
    '    Dim PayNewID As Integer = 0
    '    Dim RefNo As String = ""
    '    Dim InvNo As String = ""

    '    jNo = "PC "
    '    ttpID = 28
    '    tblID = 2 'Employee
    '    actID = 11
    '    depToID = 0

    '    If Me.IssueRadioButton.Checked Then

    '    Else

    '    End If

    '    suppID = GetCurrentEmployeeID()
    '    custID = 0
    '    nameID = suppID

    '    address = ""

    '    memo = Me.DialogJournalMemoTextBox.Text

    '    If memo = "" Then
    '        memo = desc
    '    End If
    '    cusMsg = desc

    '    tblName = "Employee"

    '    amtdue = 0

    '    paid = False
    '    dtd = Date.Today()
    '    active = True

    '    FCurrencyID = CoHomeCurrID
    '    ExRate = 1.0
    '    Curr = FCurrencyID
    '    ExchRate = ExRate

    '    Dim PettyCashAc As Integer = GetCurrentAccountID()

    '    If Me.IssueRadioButton.Checked Then 'Issue Petty Cash

    '        tAmt = CDec(SpendTextBox.Text)
    '        desc = "Petty Cash issue"

    '        Call SaveJournal(isNew, 0, dtd.Date, Date.Today(), jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, False, refunded, reconciled, opening, posted, active, FYclose, True, ConvJID, Conv, ExchRate, Curr, isForeign, False, 0, , 0)

    '        Dim m_TypedDataSet As New TypedDataset
    '        m_TypedDataSet = New TypedDataset
    '        myJID = m_TypedDataSet.GetJournalNewID

    '        jNo = TransactionSerialGen(myJID, ttpID)
    '        jBSID = 0
    '        jPLID = 0
    '        InvNo = jNo

    '        'Debit Employee AR
    '        Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, 11, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '        'Credit Petty Cash
    '        Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, PettyCashAc, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '    Else 'Return Receipts

    '        If Me.BalReceivedCheckBox.Checked Then

    '            tAmt = CDec(Me.EmpARBalTextBox.Text)
    '            desc = "Petty Cash Returned"
    '            ttpID = 28

    '            Call SaveJournal(isNew, 0, dtd.Date, Date.Today(), jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, False, refunded, reconciled, opening, posted, active, FYclose, True, ConvJID, Conv, ExchRate, Curr, isForeign, False, 0, , 0)

    '            If con.State = ConnectionState.Open Then con.Close()
    '            myJID = GetMyTableNewID("JournalID", "Journal")
    '            If con.State = ConnectionState.Open Then con.Close()

    '            jNo = TransactionSerialGen(myJID, ttpID)
    '            jBSID = 0
    '            jPLID = 0
    '            InvNo = jNo

    '            If con.State = ConnectionState.Open Then con.Close()


    '            'Credit Employee AR
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, 11, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '            'Debit Petty Cash
    '            tAmt = CDec(Me.BalanceTextBox.Text)
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, PettyCashAc, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, 0)



    '            'The Amount spend
    '            tAmt = CDec(Me.SpendTextBox.Text)
    '            desc = "Petty Cash Returned (Cash Purchase)"
    '            ttpID = 14

    '            If con.State = ConnectionState.Open Then con.Close()

    '            Call SaveJournal(isNew, 0, dtd.Date, Date.Today(), jNo, PONo, chqNo, ttpID, PettyCashAc, undepGp, depTo, PettyCashAc, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, True, ConvJID, Conv, ExchRate, Curr, isForeign, False, 0, , 0)


    '            If con.State = ConnectionState.Open Then con.Close()
    '            myJID = GetMyTableNewID("JournalID", "Journal")

    '            jNo = TransactionSerialGen(myJID, ttpID)
    '            jBSID = 0
    '            jPLID = 0
    '            InvNo = jNo

    '            If con.State = ConnectionState.Open Then con.Close()

    '            'Post Main
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, PettyCashAc, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)


    '            Dim RwCount As Integer = DialogJournalBSDataGridView.RowCount - 1
    '            Dim i As Integer = 0
    '            jPLID = 0
    '            Do While i < RwCount

    '                taxAmt = 0.0
    '                taxID = 1

    '                Dim ItemID As Integer = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridItemID.DisplayIndex, i).Value
    '                Dim Quantity As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridQuan.DisplayIndex, i).Value
    '                Dim Rate As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridRate.DisplayIndex, i).Value
    '                desc = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridDescription.DisplayIndex, i).Value
    '                amt = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridAmount.DisplayIndex, i).Value
    '                taxID = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxID.DisplayIndex, i).Value
    '                taxAmt = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxAmt.DisplayIndex, i).Value

    '                Dim ItmTypID As Integer = 0
    '                Dim StockInHID As Integer = 0
    '                Dim StockInTrsID As Integer = 0
    '                Dim COGSID As Integer = 0
    '                Dim IncomeAcID As Integer = 0
    '                Dim AssetAcID As Integer = 0
    '                Dim MyItemName As String = ""

    '                If con.State = ConnectionState.Closed Then con.Open()
    '                Dim dr As OleDbDataReader
    '                Dim Rows As New OleDbCommand
    '                Dim str As String = "SELECT * FROM Items WHERE ItemID = " & ItemID
    '                Rows.CommandText = str
    '                Rows.Connection = con
    '                dr = Rows.ExecuteReader()

    '                Do While dr.Read()
    '                    If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
    '                    If Not dr("StockInHandID") Is DBNull.Value Then StockInHID = dr("StockInHandID")
    '                    If Not dr("StockInTransID") Is DBNull.Value Then StockInTrsID = dr("StockInTransID")
    '                    If Not dr("COGSAcID") Is DBNull.Value Then COGSID = dr("COGSAcID")
    '                    If Not dr("IncAcID") Is DBNull.Value Then IncomeAcID = dr("IncAcID")
    '                    If Not dr("AssetAcID") Is DBNull.Value Then AssetAcID = dr("AssetAcID")
    '                    If Not dr("ItemName") Is DBNull.Value Then MyItemName = dr("ItemName")
    '                    Exit Do
    '                Loop

    '                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
    '                If con.State = ConnectionState.Open Then con.Close()

    '                'Save Details
    '                SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Rate, amt, taxID, taxAmt, IncomeAcID, 2, False, Date.Today())

    '                If con.State = ConnectionState.Open Then con.Close()
    '                jBSID = GetMyTableNewID("JournalBSID", "JournalBS")
    '                If con.State = ConnectionState.Open Then con.Close()

    '                If ItmTypID = 1 Or ItmTypID = 4 Then 'Services or Other Charge
    '                    ''Post Details
    '                    'Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, IncomeAcID, 1, amt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False)

    '                ElseIf ItmTypID = 2 Then 'Stock Items

    '                End If

    '                'Dr Stock in Hand
    '                Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, StockInHID, 1, (amt + taxAmt), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '                If con.State = ConnectionState.Open Then con.Close()

    '                Call ItemsValuation(ItemID, Quantity, Rate, 30, isNew, jBSID, dtd, myJID, 0, jBSID, 0, desc, jNo, Date.Today(), ttpID, nameID, tblID, tblName)

    '                i += 1
    '            Loop

    '            i = 0
    '            jBSID = 0

    '            RwCount = DialogJournalPLDataGridView.RowCount - 1
    '            Do While i < RwCount

    '                taxAmt = 0.0
    '                taxID = 1
    '                Dim BasisID As Integer = Me.DialogJournalPLDataGridView(Me.JournalPLdgridBasisID.DisplayIndex, i).Value
    '                desc = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridDescription.DisplayIndex, i).Value
    '                amt = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAmount.DisplayIndex, i).Value
    '                taxID = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxID.DisplayIndex, i).Value
    '                taxAmt = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxAmt.DisplayIndex, i).Value
    '                actID = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAccountID.DisplayIndex, i).Value

    '                Call SaveJournalPL(isNew, 0, myJID, desc, amt, taxID, taxAmt, actID, 1, False, BasisID)

    '                If con.State = ConnectionState.Open Then con.Close()
    '                jPLID = GetMyTableNewID("JournalPLID", "JournalPL")
    '                If con.State = ConnectionState.Open Then con.Close()

    '                'Dr Stock in Hand
    '                Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, (amt + taxAmt), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '                i += 1

    '            Loop

    '            'Remaining Balance
    '            If CDec(Me.BalanceTextBox.Text) > 0 Then 'Return the balance to the Petty Cash

    '                '
    '            ElseIf CDec(Me.BalanceTextBox.Text) < 0 Then 'Refund the Employee

    '                '
    '            End If

    '            ''
    '        Else 'Employee Doest Submit All

    '            tAmt = CDec(Me.SpendTextBox.Text)
    '            desc = "Petty Cash Returned"
    '            ttpID = 28

    '            Call SaveJournal(isNew, 0, dtd.Date, Date.Today(), jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, False, refunded, reconciled, opening, posted, active, FYclose, True, ConvJID, Conv, ExchRate, Curr, isForeign, False, 0, , 0)

    '            If con.State = ConnectionState.Open Then con.Close()
    '            myJID = GetMyTableNewID("JournalID", "Journal")
    '            If con.State = ConnectionState.Open Then con.Close()

    '            jNo = TransactionSerialGen(myJID, ttpID)
    '            jBSID = 0
    '            jPLID = 0
    '            InvNo = jNo

    '            If con.State = ConnectionState.Open Then con.Close()


    '            'Credit Employee AR
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, 11, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)



    '            'Debit Expenses
    '            tAmt = CDec(Me.SpendTextBox.Text)
    '            desc = "Petty Cash Returned (Cash Purchase)"
    '            ttpID = 14

    '            If con.State = ConnectionState.Open Then con.Close()

    '            Call SaveJournal(isNew, 0, dtd.Date, Date.Today(), jNo, PONo, chqNo, ttpID, PettyCashAc, undepGp, depTo, PettyCashAc, 2, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, True, ConvJID, Conv, ExchRate, Curr, isForeign, False, 0, , 0)


    '            If con.State = ConnectionState.Open Then con.Close()
    '            myJID = GetMyTableNewID("JournalID", "Journal")

    '            jNo = TransactionSerialGen(myJID, ttpID)
    '            jBSID = 0
    '            jPLID = 0
    '            InvNo = jNo

    '            If con.State = ConnectionState.Open Then con.Close()

    '            'Debit Expenses
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, PettyCashAc, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)


    '            'Stock Management
    '            Dim RwCount As Integer = DialogJournalBSDataGridView.RowCount - 1
    '            Dim i As Integer = 0
    '            jPLID = 0
    '            Do While i < RwCount

    '                taxAmt = 0.0
    '                taxID = 1

    '                Dim ItemID As Integer = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridItemID.DisplayIndex, i).Value
    '                Dim Quantity As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridQuan.DisplayIndex, i).Value
    '                Dim Rate As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridRate.DisplayIndex, i).Value
    '                desc = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridDescription.DisplayIndex, i).Value
    '                amt = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridAmount.DisplayIndex, i).Value
    '                taxID = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxID.DisplayIndex, i).Value
    '                taxAmt = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxAmt.DisplayIndex, i).Value

    '                Dim ItmTypID As Integer = 0
    '                Dim StockInHID As Integer = 0
    '                Dim StockInTrsID As Integer = 0
    '                Dim COGSID As Integer = 0
    '                Dim IncomeAcID As Integer = 0
    '                Dim AssetAcID As Integer = 0
    '                Dim MyItemName As String = ""

    '                If con.State = ConnectionState.Closed Then con.Open()
    '                Dim dr As OleDbDataReader
    '                Dim Rows As New OleDbCommand
    '                Dim str As String = "SELECT * FROM Items WHERE ItemID = " & ItemID
    '                Rows.CommandText = str
    '                Rows.Connection = con
    '                dr = Rows.ExecuteReader()

    '                Do While dr.Read()
    '                    If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
    '                    If Not dr("StockInHandID") Is DBNull.Value Then StockInHID = dr("StockInHandID")
    '                    If Not dr("StockInTransID") Is DBNull.Value Then StockInTrsID = dr("StockInTransID")
    '                    If Not dr("COGSAcID") Is DBNull.Value Then COGSID = dr("COGSAcID")
    '                    If Not dr("IncAcID") Is DBNull.Value Then IncomeAcID = dr("IncAcID")
    '                    If Not dr("AssetAcID") Is DBNull.Value Then AssetAcID = dr("AssetAcID")
    '                    If Not dr("ItemName") Is DBNull.Value Then MyItemName = dr("ItemName")
    '                    Exit Do
    '                Loop

    '                If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
    '                If con.State = ConnectionState.Open Then con.Close()

    '                'Save Details
    '                SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Rate, amt, taxID, taxAmt, IncomeAcID, 2, False, Date.Today())

    '                If con.State = ConnectionState.Open Then con.Close()
    '                jBSID = GetMyTableNewID("JournalBSID", "JournalBS")
    '                If con.State = ConnectionState.Open Then con.Close()

    '                If ItmTypID = 1 Or ItmTypID = 4 Then 'Services or Other Charge
    '                    ''Post Details
    '                    'Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, IncomeAcID, 1, amt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False)

    '                ElseIf ItmTypID = 2 Then 'Stock Items

    '                End If

    '                'Dr Stock in Hand
    '                Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, StockInHID, 1, (amt + taxAmt), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '                If con.State = ConnectionState.Open Then con.Close()

    '                Call ItemsValuation(ItemID, Quantity, Rate, 30, isNew, jBSID, dtd, myJID, 0, jBSID, 0, desc, jNo, Date.Today(), ttpID, nameID, tblID, tblName)

    '                i += 1
    '            Loop

    '            i = 0
    '            jBSID = 0

    '            RwCount = DialogJournalPLDataGridView.RowCount - 1
    '            Do While i < RwCount

    '                taxAmt = 0.0
    '                taxID = 1
    '                Dim BasisID As Integer = Me.DialogJournalPLDataGridView(Me.JournalPLdgridBasisID.DisplayIndex, i).Value
    '                desc = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridDescription.DisplayIndex, i).Value
    '                amt = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAmount.DisplayIndex, i).Value
    '                taxID = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxID.DisplayIndex, i).Value
    '                taxAmt = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxAmt.DisplayIndex, i).Value
    '                actID = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAccountID.DisplayIndex, i).Value

    '                Call SaveJournalPL(isNew, 0, myJID, desc, amt, taxID, taxAmt, actID, 1, False, BasisID)

    '                If con.State = ConnectionState.Open Then con.Close()
    '                jPLID = GetMyTableNewID("JournalPLID", "JournalPL")
    '                If con.State = ConnectionState.Open Then con.Close()

    '                'Dr Stock in Hand
    '                Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, (amt + taxAmt), posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, False, True)

    '                i += 1

    '            Loop

    '            'Remaining Balance
    '            If CDec(Me.BalanceTextBox.Text) > 0 Then 'Return the balance to the Petty Cash

    '            ElseIf CDec(Me.BalanceTextBox.Text) < 0 Then 'Refund the Employee

    '            End If


    '        End If


    '    End If

    'End Sub


    Private Sub BSPLSaveDelete()


        Dim EmpID As Integer = GetCurrentEmployeeID()

        'Delete the Records
        If con.State = ConnectionState.Closed Then con.Open()

        If Me.IssueRadioButton.Checked Then


            Dim RwCount As Integer = DialogJournalBSDataGridView.RowCount - 1
            Dim i As Integer = 0
            'BS
            Do While i < RwCount

                Dim ItemID As Integer = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridItemID.DisplayIndex, i).Value
                Dim Description As String = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridDescription.DisplayIndex, i).Value
                Dim Quan As Integer = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridQuan.DisplayIndex, i).Value
                Dim Rate As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridRate.DisplayIndex, i).Value
                Dim Amount As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridAmount.DisplayIndex, i).Value
                Dim TaxID As Integer = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxID.DisplayIndex, i).Value
                Dim TaxAmt As Double = Me.DialogJournalBSDataGridView(Me.DialogJournalBSDataGridTaxAmt.DisplayIndex, i).Value
                Dim AccountID As Integer = 0
                Dim DrCrID As Integer = 0
                Dim TransTypeID As Integer = 0
                Dim Weight As Double = Me.DialogJournalBSDataGridView(Me.JournalBSdgridPackedWeight.DisplayIndex, i).Value
                Dim Volume As Double = Me.DialogJournalBSDataGridView(Me.JournalBSdgridPackedVolume.DisplayIndex, i).Value
                Dim DeliveryModeID As Integer = Me.DialogJournalBSDataGridView(Me.JournalBSdgridDeliveryModeID.DisplayIndex, i).Value
                Dim ActivityID As Integer = Me.DialogJournalBSDataGridView(Me.dgvActivityID.DisplayIndex, i).Value
                Dim ProjectID As Integer = 0
                Dim Reconciled As Boolean = False

                Dim Rows As New OleDbCommand("INSERT INTO JournalBSPettyCash (" & _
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
                                             "TransTypeID," & _
                                             "PackedWeight," & _
                                             "PackedVolume," & _
                                             "DeliveryModeID," & _
                                             "ProjectID," & _
                                             "EmployeeID," & _
                                             "Reconciled," & _
                                            "ActivityID," & _
                                            "LastUpdated)" & _
                                             " VALUES (" & 0 & ", " & _
                                             ItemID & ", """ & _
                                             Description & """, " & _
                                             Quan & ", " & _
                                             Rate & ", " & _
                                             Amount & ", " & _
                                             TaxID & ", " & _
                                             TaxAmt & ", " & _
                                             AccountID & ", " & _
                                             DrCrID & ", " & _
                                             TransTypeID & ", " & _
                                             Weight & ", " & _
                                             Volume & ", " & _
                                             DeliveryModeID & ", " & _
                                             ProjectID & ", " & _
                                             EmpID & ", " & _
                                             Reconciled & ", " & _
                                            ActivityID & ", '" & _
                                                Date.Now() & "')", con)

                Rows.ExecuteNonQuery()
                Rows.Dispose()

                i += 1
            Loop

            RwCount = DialogJournalPLDataGridView.RowCount - 1
            i = 0

            'PL
            Do While i < RwCount
                Dim Description As String = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridDescription.DisplayIndex, i).Value
                Dim Amount As Double = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAmount.DisplayIndex, i).Value
                Dim TaxID As Integer = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxID.DisplayIndex, i).Value
                Dim TaxAmt As Double = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridTaxAmt.DisplayIndex, i).Value
                Dim AccountID As Integer = Me.DialogJournalPLDataGridView(Me.DialogJournalPLDataGridAccountID.DisplayIndex, i).Value
                Dim DrCrID As Integer = 0
                Dim BasisID As Integer = Me.DialogJournalPLDataGridView(Me.JournalPLdgridBasisID.DisplayIndex, i).Value
                Dim ProjectID As Integer = 0
                Dim ActivityID As Integer = Me.DialogJournalPLDataGridView(Me.dgvExpensesActivityID.DisplayIndex, i).Value


                Dim Rows As New OleDbCommand("INSERT INTO JournalPLPettyCash (" & _
                                             "JournalID, " & _
                                             "Description, " & _
                                             "Amount, " & _
                                             "TaxID, " & _
                                             "TaxAmt, " & _
                                             "AccountID, " & _
                                             "DrCrID, " & _
                                             "BasisID, " & _
                                             "ProjectID, " & _
                                             "EmployeeID, " & _
                                             "Reconciled, " & _
                                            "ActivityID, " & _
                                            "LastUpdated)" & _
                                             " VALUES (" & 0 & ", """ & _
                                             Description & """, " & _
                                             Amount & ", " & _
                                             TaxID & ", " & _
                                             TaxAmt & ", " & _
                                             AccountID & ", " & _
                                             DrCrID & ", " & _
                                             BasisID & ", " & _
                                             ProjectID & ", " & _
                                             EmpID & ", " & _
                                             False & ", " & _
                                            ActivityID & ", '" & _
                                             Date.Now() & "')", con)

                Rows.ExecuteNonQuery()

                i += 1
            Loop

        Else
          
            Dim BSRows As New OleDbCommand("DELETE FROM JournalBSPettyCash WHERE EmployeeID = " & EmpID, con)
            BSRows.ExecuteNonQuery()

            Dim PLRows As New OleDbCommand("DELETE FROM JournalPLPettyCash WHERE EmployeeID = " & EmpID, con)
            PLRows.ExecuteNonQuery()

        End If

        If con.State = ConnectionState.Open Then con.Close()

    End Sub


    Private Sub BalReceivedCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BalReceivedCheckBox.CheckedChanged

        If FrmShown And Not FrmClosing Then
            If Me.BalReceivedCheckBox.Checked Then
                Me.BalReceivedTextBox.Enabled = True
                Me.BalReceivedTextBox.Text = Me.BalanceTextBox.Text
                If CDec(Me.BalanceTextBox.Text) >= 0 Then
                    Me.BalReceivedTextBox.Text = Me.BalanceTextBox.Text
                Else
                    Me.BalReceivedTextBox.Text = (CDec(Me.BalanceTextBox.Text) * -1)
                End If
            Else
                Me.BalReceivedTextBox.Enabled = False
                Me.BalReceivedTextBox.Text = 0
            End If
            FormatMe(Me.BalReceivedTextBox)
        End If


    End Sub

    Private Sub BalReceivedTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles BalReceivedTextBox.Leave
        If FrmShown And Not FrmClosing Then
            FormatMe(Me.BalReceivedTextBox)
        End If
    End Sub

    Private Sub BalReceivedTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BalReceivedTextBox.TextChanged
        If FrmShown And Not FrmClosing Then
            ValidateMe(Me.BalReceivedTextBox)
            If Me.BalReceivedTextBox.Text = "" Then Me.BalReceivedTextBox.Text = 0
            If CDec(Me.BalanceTextBox.Text) >= 0 Then
                If CDec(Me.BalReceivedTextBox.Text) > CDec(BalanceTextBox.Text) Then Me.BalReceivedTextBox.Text = Me.BalanceTextBox.Text
            Else
                If CDec(Me.BalReceivedTextBox.Text) > (CDec(BalanceTextBox.Text) * -1) Then Me.BalReceivedTextBox.Text = (CDec(Me.BalanceTextBox.Text) * -1)
            End If
        End If
    End Sub

    Private Sub EditEmpButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditEmpButton.Click

        If Me.EmployeeComboBox.SelectedIndex = -1 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentEmployeeID()
            '  Me.EmployeeID = MyID

            Call EditRecordMessage()

            Dim frm As New EmployeeDialog

            With frm

                .DataSource = .MyDataSet
                .EmployeeID = MyID

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEmployeeList()

        End If
    End Sub

    Private Sub EditAccButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditAccButton.Click

        If Me.PettyCashAcComboBox.SelectedIndex = -1 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentAccountID()
            '  Me.EmployeeID = MyID

            Call EditRecordMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = MyID

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadAccountList()

        End If
    End Sub

    Private Sub DialogJournalPLDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogJournalPLDataGridView.CellContentClick

    End Sub

    Private Sub RequestNoIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RequestNoIDComboBox.SelectedIndexChanged
        If FrmShown Then
            If Me.EmployeeComboBox.SelectedIndex = -1 Then
                Call NoRecordMessage()
            Else

                Dim MyID As Integer = GetCurrentRequisitionID()
                '  Me.EmployeeID = MyID
                Me.MyTabControl.SelectedTab = ItemsRequestedTabPage

                'Fill the Grid from the Requsition
                'Check this Grid
                Call LoadItemsPORequest(MyID)

            End If
        End If
    End Sub

    Private Sub LoadItemsPORequest(ByVal PORID As Integer, Optional ByVal isPO As Boolean = False)

        Me.ItemDataGridView.Rows.Clear()
        Dim allowsNewRws As Boolean = True

        If Me.ItemDataGridView.AllowUserToAddRows = False Then
            allowsNewRws = False
        End If
        'TODO: Filter the search by the Department of the Login User

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim RecAffected As Integer = 0
        Dim dr As OleDbDataReader
        If isPO Then
            Dim Rows As New OleDbCommand("SELECT * FROM POStore WHERE PIID =  " & PORID, NewCon)
            dr = Rows.ExecuteReader
        Else
            Dim Rows As New OleDbCommand("SELECT * FROM POStore WHERE Quantity > 0 And PIID =  " & PORID, NewCon)
            dr = Rows.ExecuteReader

        End If

        If allowsNewRws = False Then Me.ItemDataGridView.AllowUserToAddRows = True

        Dim POStoreID As Integer = 0
        Dim ItemID As Integer = 0
        Dim CurrID As Integer = 1
        Dim Quantity As Double = 0.0
        Dim TotalQuantsDelvrd As Double = 0.0
        Dim QuantsNow As Double = 0.0
        Dim Rate As Double = 0.0
        Dim Desc As String = ""
        Dim UserID As Integer = 0
        Dim DateRequested As Date = Date.Today()
        Dim DateRequired As Date = Date.Today()
        Dim BSProjectID As Integer = 0
        Dim BSGrantID As Integer = 0
        Dim BSLevel As Integer = 0
        Dim EmpID As Integer = 0
        Dim TotalAmt As Double = 0.0
        Dim LUpdated As Date = Date.Today
        Dim isIssued As Boolean = False


        Do While dr.Read()

            POStoreID = 0
            ItemID = 0
            CurrID = 1
            Quantity = 0.0
            TotalQuantsDelvrd = 0.0
            Rate = 0.0
            Desc = ""
            UserID = 0
            DateRequested = Date.Today()
            DateRequired = Date.Today()
            BSProjectID = 0
            BSGrantID = 0
            BSLevel = 0
            EmpID = 0
            TotalAmt = 0
            LUpdated = Date.Today()
            isIssued = False

            If Not dr("POStoreID") Is DBNull.Value Then POStoreID = dr("POStoreID")
            If Not dr("ItemID") Is DBNull.Value Then ItemID = dr("ItemID")
            If Not dr("CurrencyID") Is DBNull.Value Then CurrID = dr("CurrencyID")
            If Not dr("Quantity") Is DBNull.Value Then Quantity = dr("Quantity")
            If Not dr("Rate") Is DBNull.Value Then Rate = dr("Rate")
            If Not dr("Description") Is DBNull.Value Then Desc = dr("Description")
            If Not dr("UserID") Is DBNull.Value Then UserID = dr("UserID")
            If Not dr("DateRequested") Is DBNull.Value Then DateRequested = dr("DateRequested")
            If Not dr("DateRequired") Is DBNull.Value Then DateRequired = dr("DateRequired")
            If Not dr("ProjectID") Is DBNull.Value Then BSProjectID = dr("ProjectID")
            If Not dr("GrantID") Is DBNull.Value Then BSGrantID = dr("GrantID")
            If Not dr("Level") Is DBNull.Value Then BSLevel = dr("Level")
            If Not dr("EmployeeID") Is DBNull.Value Then EmpID = dr("EmployeeID")
            If Not dr("TotalAmt") Is DBNull.Value Then TotalAmt = dr("TotalAmt")
            If Not dr("TotalIssued") Is DBNull.Value Then TotalQuantsDelvrd = dr("TotalIssued")
            If Not dr("LastUpdated") Is DBNull.Value Then LUpdated = dr("LastUpdated")

            'Get the Item Details
            'Get the Status Of The respective Depts
            'Get the Projects Names

            Me.ItemDataGridView.Rows.Add()
            Dim newRw As Integer = Me.ItemDataGridView.NewRowIndex - 1
            Me.ItemDataGridView(Me.dgvPOStoreID.DisplayIndex, newRw).Value = POStoreID
            Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, newRw).Value = GetFieldVal("Items", "ItemName", "ItemID = " & ItemID, "ItemID > 0", )
            Me.ItemDataGridView(Me.dgvCurrencyID.DisplayIndex, newRw).Value = CurrID
            Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, newRw).Value = Quantity
            Me.ItemDataGridView(Me.dgridPurchaseCost.DisplayIndex, newRw).Value = Rate
            Me.ItemDataGridView(Me.dgridPurchaseDesc.DisplayIndex, newRw).Value = Desc
            Me.ItemDataGridView(Me.DialogJournalBSDataGridNodeLevel.DisplayIndex, newRw).Value = BSLevel
            Me.ItemDataGridView(Me.dgvItemtype.DisplayIndex, newRw).Value = GetItemType(ItemID)
            Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, newRw).Value = TotalAmt
            Me.ItemDataGridView(Me.dgvInqID.DisplayIndex, newRw).Value = PORID
            Me.ItemDataGridView(Me.dgvQuanRequested.DisplayIndex, newRw).Value = Quantity
            Me.ItemDataGridView(Me.dgvEmpID.DisplayIndex, newRw).Value = EmpID
            Me.ItemDataGridView(Me.dgvQuantsIssued.DisplayIndex, newRw).Value = TotalQuantsDelvrd

        

            If BSLevel > 1 Then 'Activity/BudgetLines
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, newRw).Value = BSProjectID
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProject.DisplayIndex, newRw).Value = "General Church"
                Me.ItemDataGridView(Me.dgvActivity.DisplayIndex, newRw).Value = "No Activity"
                Me.ItemDataGridView(Me.dgvActID.DisplayIndex, newRw).Value = BSGrantID


            Else 'Project
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, newRw).Value = BSProjectID
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProject.DisplayIndex, newRw).Value = "General Church"
                Me.ItemDataGridView(Me.dgvActivity.DisplayIndex, newRw).Value = "-No Activity-"
                Me.ItemDataGridView(Me.dgvActID.DisplayIndex, newRw).Value = 0


            End If


            Me.ItemDataGridView(Me.dgvStockInHand.DisplayIndex, newRw).Value = 99



        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        If allowsNewRws = False Then Me.ItemDataGridView.AllowUserToAddRows = False


        'Check if there's an Opening Balance first
        Dim Gp As DataTable = Nothing
        ValDepartmentID = 0
        Dim rowsk As Integer = 0

        Gp = GetDataTable("POItemsRequest", "*", {"PORequestID = " & PORID})
        If IsNothing(Gp) OrElse Gp.Rows.Count = 0 Then
            ValDepartmentID = 0
        End If
        rowsk = Gp.Rows.Count

        For g As Integer = 0 To rowsk - 1
            ValDepartmentID = Gp.Rows(g)("DepartmentID")
            Exit For
        Next
    End Sub

End Class