Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data

Public Class StoresItemsPORequestList

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False

#Region "Journal"

    'Journal
    Dim isNew As Boolean = True
    Dim myJID As Integer
    Dim dtd As Date = Date.Today()
    Dim jNo As String = "Ref"
    Dim PONo As String = ""
    Dim chqNo As String = ""
    Dim ttpID As Integer = 2
    Dim actID As Integer = 21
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
    Dim tblName As String = "Supplier"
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
    Dim Curr As Integer = 0

    'BS
    Dim myBSID As Integer = 0
    Dim jID As Integer = 0
    Dim itemID As Integer = 38 'Rental Service
    Dim desc As String = ""
    Dim quan As Double = 0.0
    Dim rate As Double = 0.0
    Dim amt As Double = 0.0
    Dim taxID As Integer = 1
    Dim taxAmt As Double = 0.0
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

#End Region

    Private Sub StoresItemsPORequestList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub StoresItemsPORequestList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        If con.State = ConnectionState.Open Then con.Close()
        FrmClosing = True

    End Sub
    Private Sub StoresItemsPORequestList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TaxCodeTableAdapter.Fill(Me.MainDataSet.TaxCode)
        Me.ItemsTableAdapter.Fill(Me.MainDataSet.Items)
        Me.POItemsRequestTableAdapter.Fill(Me.MainDataSet.POItemsRequest)

        'Me.SplitContainer2.Panel2Collapsed = True

        Call LoadSupplierList()

    End Sub


    Private Sub StoresItemsPORequestList_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SizeChanged

        If FrmShown Then

            Me.ItemsTableAdapter.Fill(Me.MainDataSet.Items)
            Me.POItemsRequestTableAdapter.Fill(Me.MainDataSet.POItemsRequest)
            Call GetItemDetails()
        End If


    End Sub

    Private Sub StoresItemsPORequestList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        FrmShown = True
        Call GetItemDetails()
        'Call ApproveValidate()

    End Sub

    Private Sub LoadPORequest()

        Try

            Dim SrchStr As String = ""

            'TODO: Filter the search by the Department of the Login User
            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand
            Dim str As String = "SELECT * FROM POItemsRequest" & SrchStr

            Rows.CommandText = str
            Rows.Connection = con
            dr = Rows.ExecuteReader

            Me.ItemsDataGridView.AllowUserToAddRows = True

            Do While dr.Read()

                Dim PORequestID As Integer = 0
                Dim DateRequested As Date = Date.Today()
                Dim ItemID As Integer = 0
                Dim Quantity As Double = 0.0
                Dim Issued As Boolean = False
                Dim POCreated As Boolean = False
                Dim Cancelled As Boolean = False
                Dim Approved As Boolean = False
                Dim Received As Boolean = False
                Dim UserID As Integer = 0

                If Not dr("PORequestID") Is DBNull.Value Then PORequestID = dr("PORequestID")
                If Not dr("DateRequested") Is DBNull.Value Then DateRequested = dr("DateRequested")
                If Not dr("ItemID") Is DBNull.Value Then ItemID = dr("ItemID")
                If Not dr("Quantity") Is DBNull.Value Then Quantity = dr("Quantity")
                If Not dr("Issued") Is DBNull.Value Then Issued = dr("Issued")
                If Not dr("POCreated") Is DBNull.Value Then POCreated = dr("POCreated")
                If Not dr("Cancelled") Is DBNull.Value Then Cancelled = dr("Cancelled")
                If Not dr("Approved") Is DBNull.Value Then Approved = dr("Approved")
                If Not dr("Received") Is DBNull.Value Then Received = dr("Received")
                If Not dr("UserID") Is DBNull.Value Then UserID = dr("UserID")


                Me.ItemsDataGridView.Rows.Add()
                Dim newRw As Integer = Me.ItemsDataGridView.NewRowIndex - 1

                Me.ItemsDataGridView(Me.dgridPORequestID.DisplayIndex, newRw).Value = PORequestID
                Me.ItemsDataGridView(Me.dgridDateRequested.DisplayIndex, newRw).Value = DateRequested
                Me.ItemsDataGridView(Me.dgridItemID.DisplayIndex, newRw).Value = ItemID
                Me.ItemsDataGridView(Me.dgridPurchaseDesc.DisplayIndex, newRw).Value = ItemID
                Me.ItemsDataGridView(Me.dgirdQuantity.DisplayIndex, newRw).Value = Quantity
                Me.ItemsDataGridView(Me.dgridPurchaseCost.DisplayIndex, newRw).Value = ItemID
                Me.ItemsDataGridView(Me.dgridIssued.DisplayIndex, newRw).Value = Issued
                Me.ItemsDataGridView(Me.dgridPOCreated.DisplayIndex, newRw).Value = POCreated
                Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, newRw).Value = Cancelled
                Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, newRw).Value = Approved
                Me.ItemsDataGridView(Me.dgridReceived.DisplayIndex, newRw).Value = Received
                Me.ItemsDataGridView(Me.dgridUserID.DisplayIndex, newRw).Value = UserID

            Loop

        Catch ex As Exception
            MessageBox.Show("Error Loading Items: " & ex.Message, "Error")
        End Try

        If con.State = ConnectionState.Open Then con.Close()
        Me.ItemsDataGridView.AllowUserToAddRows = False

    End Sub


    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click

        tAmt = 0.0
        Try

            If ValidateGrid() Then

                Dim RwCount As Integer = ItemsDataGridView.RowCount
                Dim i As Integer = 0

                If con.State = ConnectionState.Closed Then con.Open()

                Do While i < RwCount

                    Dim ItemID As Integer = Me.ItemsDataGridView(Me.dgridItemID.DisplayIndex, i).Value
                    Dim Quantity As Double = Me.ItemsDataGridView(Me.dgirdQuantity.DisplayIndex, i).Value
                    Dim Cost As Double = Me.ItemsDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value
                    Dim Amt As Double = Me.ItemsDataGridView(Me.dgridAmount.DisplayIndex, i).Value
                    Dim TaxAmt As Double = Me.ItemsDataGridView(Me.dgridTaxAmount.DisplayIndex, i).Value

                    Dim Rows As New OleDbCommand

                    Dim Str As String = "UPDATE POItemsRequest SET Quantity = " & Quantity & _
                        ", Description = """ & Me.ItemsDataGridView(Me.dgridPurchaseDesc.DisplayIndex, i).Value & _
                        """, Issued = " & Me.ItemsDataGridView(Me.dgridIssued.DisplayIndex, i).Value & _
                        ", POCreated = " & Me.ItemsDataGridView(Me.dgridPOCreated.DisplayIndex, i).Value & _
                        ", Cancelled = " & Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, i).Value & _
                        ", Approved = " & Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, i).Value & _
                        ", Received = " & Me.ItemsDataGridView(Me.dgridReceived.DisplayIndex, i).Value & _
                        ", [Memo] = """ & Me.ItemsDataGridView(Me.dgridMemo.DisplayIndex, i).Value & _
                        """ WHERE (PORequestID = " & Me.ItemsDataGridView(Me.dgridPORequestID.DisplayIndex, i).Value & ")"

                    Rows.CommandText = Str
                    Rows.Connection = con
                    Rows.ExecuteNonQuery()

                    'Create Purchase Order
                    If Me.ItemsDataGridView(Me.dgridPOCreated.DisplayIndex, i).Value Then

                        tAmt += (Amt + TaxAmt)

                    End If

                    i += 1

                Loop

                If con.State = ConnectionState.Open Then con.Close()

                If tAmt > 0 Then

                    delvd = Me.DeliveredCheckBox.Checked
                    If Me.SupplierIDComboBox.SelectedIndex >= -1 Then
                        suppID = GetCurrentSupplierID()
                    End If

                    'Create the PO
                    If Me.MemoTextBox.Text <> "" Then
                        memo = Me.MemoTextBox.Text
                    Else
                        memo = "Purchase Order"
                    End If

                    Call CreatePO()

                End If

                MainMDI.StatusLabel.Text = "PO Request successfully Updated"
                Me.Close()

            End If

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Close()
    End Sub

    Private Function ValidateGrid()

        Dim Valid As Boolean = True
        Dim RwCount As Integer = ItemsDataGridView.RowCount - 1
        Dim i As Integer = 0

        If RwCount = 0 Then
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Items listed"
            Return Valid
            Exit Function
        End If

        Do While i < RwCount

            If Me.ItemsDataGridView(Me.dgirdQuantity.DisplayIndex, i).Value Is Nothing Then
                Valid = False
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No item selected: Row (" & i + 1 & ")"
                Return Valid
                Exit Function

            End If

            i += 1
        Loop

        Return Valid

    End Function

    Private Sub ItemsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellContentClick

    End Sub

    Private Sub ItemsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ItemsDataGridView.DataError

    End Sub
    Private Sub ItemsDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellEnter

    End Sub

    Private Sub ItemsDataGridView_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ItemsDataGridView.CurrentCellDirtyStateChanged

        If ItemsDataGridView.IsCurrentCellDirty Then
            ItemsDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
        MainMDI.StatusLabel.Text = "Ready"
        MainMDI.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub ItemsDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellLeave

        If Me.ItemsDataGridView.IsCurrentCellInEditMode = True Then

            Call ApproveValidate()

            'Dim RejectedIndex As Integer = Me.dgridRejected.DisplayIndex
            'Dim ApprovedIndex As Integer = Me.dgridApproved.DisplayIndex

            'If Me.ItemsDataGridView.CurrentCell.ColumnIndex = RejectedIndex Then
            '    Call ApproveValidate()
            'End If

            'If Me.ItemsDataGridView.CurrentCell.ColumnIndex = ApprovedIndex Then
            '    Call ApproveValidate()
            'End If

        End If

    End Sub

    Private Sub GetItemDetails()

        Dim RwCount As Integer = ItemsDataGridView.RowCount
        Dim i As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()

        Do While i < RwCount

            If LoginGroupID = 2 Then
                If Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, i).Value Then
                    Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, i).ReadOnly = True
                    Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, i).ReadOnly = False
                Else
                    Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, i).ReadOnly = False
                End If

                If Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, i).Value Then
                    Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, i).ReadOnly = True
                    Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, i).ReadOnly = False
                Else
                    Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, i).ReadOnly = False
                End If
            End If

            Dim ItmID As Integer = Me.ItemsDataGridView(Me.dgridItemID.DisplayIndex, i).Value
            Me.ItemsDataGridView(Me.dgridTaxID.DisplayIndex, i).Value = 1
            Dim Cost As Double = 0.0

            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand
            Dim str As String = "SELECT * FROM Items WHERE ItemID = " & ItmID
            Rows.CommandText = str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()
                If Not dr("Cost") Is DBNull.Value Then Cost = dr("Cost")
                Exit Do
            Loop
            Me.ItemsDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value = Cost



            Dim TaxID As Integer = Me.ItemsDataGridView(Me.dgridTaxID.DisplayIndex, i).Value
            Dim Quan As Double = Me.ItemsDataGridView(Me.dgirdQuantity.DisplayIndex, i).Value
            Dim Rate As Double = Me.ItemsDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value
            Dim Amount As Double = Quan * Rate

            Dim TRate As Double = 0.0
            Dim TaxRate As Double = 0.0
            Dim TaxAmt As Double = 0.0

            Dim dr1 As OleDbDataReader
            Dim Rows1 As New OleDbCommand
            Dim str1 As String = "SELECT * FROM TaxCode WHERE TaxID = " & TaxID
            Rows1.CommandText = str1
            Rows1.Connection = con
            dr1 = Rows1.ExecuteReader()

            Do While dr1.Read()
                If Not dr1("Rate") Is DBNull.Value Then TRate = dr1("Rate")
                Exit Do
            Loop

            If Not dr1 Is Nothing Then If Not dr1.IsClosed Then dr1.Close()

            If TRate = 0 Then
                TaxRate = 0
            Else
                TaxRate = TRate / 100
            End If
            TaxAmt = TaxRate * Amount

            Me.ItemsDataGridView(Me.dgridAmount.DisplayIndex, i).Value = Amount
            Me.ItemsDataGridView(Me.dgridTaxAmount.DisplayIndex, i).Value = TaxAmt

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            i += 1
        Loop

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Sub ApproveValidate()

        Dim RwCount As Integer = ItemsDataGridView.RowCount
        Dim i As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()

        Do While i < RwCount

            If LoginGroupID = 2 Then
                If Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, i).Value Then
                    Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, i).ReadOnly = True
                    Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, i).ReadOnly = False
                Else
                    Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, i).ReadOnly = False
                End If

                If Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, i).Value Then
                    Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, i).ReadOnly = True
                    Me.ItemsDataGridView(Me.dgridApproved.DisplayIndex, i).ReadOnly = False
                Else
                    Me.ItemsDataGridView(Me.dgridRejected.DisplayIndex, i).ReadOnly = False
                End If
            End If

            Dim TaxID As Integer = Me.ItemsDataGridView(Me.dgridTaxID.DisplayIndex, i).Value
            Dim Quan As Double = Me.ItemsDataGridView(Me.dgirdQuantity.DisplayIndex, i).Value
            Dim Rate As Double = Me.ItemsDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value
            Dim Amount As Double = Quan * Rate

            Dim TRate As Double = 0.0
            Dim TaxRate As Double = 0.0
            Dim TaxAmt As Double = 0.0

            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand
            Dim str As String = "SELECT * FROM TaxCode WHERE TaxID = " & TaxID
            Rows.CommandText = str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()
                If Not dr("Rate") Is DBNull.Value Then TRate = dr("Rate")
                Exit Do
            Loop

            If TRate = 0 Then
                TaxRate = 0
            Else
                TaxRate = TRate / 100
            End If
            TaxAmt = TaxRate * Amount

            Me.ItemsDataGridView(Me.dgridAmount.DisplayIndex, i).Value = Amount
            Me.ItemsDataGridView(Me.dgridTaxAmount.DisplayIndex, i).Value = TaxAmt

            i += 1
        Loop

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Sub LoadSupplierList()

        Dim item As ListItem 'this is a class file

        Try

            Me.SupplierIDComboBox.Items.Clear()
            Me.SupplierIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Dim Count As Integer = 0

            Dim coNam As String = ""
            Dim FNam As String = ""
            Dim SNam As String = ""
            Dim MNam As String = ""
            Dim EmpNo As String = ""

            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Str As String = "SELECT * FROM Employee WHERE isSupplier = True"
            Dim myRows As New OleDbCommand
            myRows.CommandText = Str
            myRows.Connection = con
            dr = myRows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                coNam = ""
                FNam = ""
                SNam = ""
                MNam = ""

                If Not dr("EmployeeID") Is DBNull.Value Then MyID = dr("EmployeeID")
                If Not dr("CompanyName") Is DBNull.Value Then coNam = dr("CompanyName")
                If Not dr("FirstName") Is DBNull.Value Then FNam = dr("FirstName")
                If Not dr("Surname") Is DBNull.Value Then SNam = dr("Surname")
                If Not dr("MiddleName") Is DBNull.Value Then MNam = dr("MiddleName")

                If coNam <> "" Then
                    Nam = coNam
                Else
                    Nam = FNam & " " & MNam & " " & SNam
                End If
                item = New ListItem(Nam, MyID)

                Count += 1
                Me.SupplierIDComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.SupplierIDComboBox.EndUpdate()
            Me.SupplierIDComboBox.SelectedIndex = -1
            If Count > 0 Then Me.SupplierIDComboBox.Text = "-Select Supplier-" Else Me.SupplierIDComboBox.Text = "-No Suppliers-"

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Supplier", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentSupplierID() As Integer

        If Me.SupplierIDComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.SupplierIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub CreatePO()

        jNo = "PO "
        ttpID = 2
        tblID = 2 'Supplier
        actID = 21 'Account Payable

        nameID = suppID

        address = ""
        desc = memo

        tblName = "Supplier"

        cusMsg = "PO"

        amtdue = tAmt

        paid = False
        ExchRate = ExRate
        Curr = FCurrencyID
        dtd = Date.Today()
        active = True


        Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtd.Date, 0)

        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset
        myJID = m_TypedDataSet.GetJournalNewID

        jNo = TransactionSerialGen(myJID, 2)
        jBSID = 0
        jPLID = 0
        InvNo = jNo

        'Post Main
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


        Dim RwCount As Integer = ItemsDataGridView.RowCount
        Dim i As Integer = 0

        Do While i < RwCount

            If Me.ItemsDataGridView(Me.dgridPOCreated.DisplayIndex, i).Value Then

                taxAmt = 0.0
                taxID = 1

                Dim ItemID As Integer = Me.ItemsDataGridView(Me.dgridItemID.DisplayIndex, i).Value
                Dim Quantity As Double = Me.ItemsDataGridView(Me.dgirdQuantity.DisplayIndex, i).Value
                Dim Cost As Double = Me.ItemsDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value
                Dim TaxableAmt As Double = Me.ItemsDataGridView(Me.dgridAmount.DisplayIndex, i).Value
                Dim TxAmt As Double = Me.ItemsDataGridView(Me.dgridTaxAmount.DisplayIndex, i).Value
                taxID = Me.ItemsDataGridView(Me.dgridTaxID.DisplayIndex, i).Value

                taxAmt = TxAmt
                desc = Me.ItemsDataGridView(Me.dgridPurchaseDesc.DisplayIndex, i).Value
                amt = TaxableAmt '(Quantity * Cost)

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

                If ItmTypID = 1 Then 'Services (To be Confirmed

                    'Save Details
                    SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Cost, amt, taxID, taxAmt, AssetAcID, 1, False, Date.Today(), ttpID)
                    jBSID = m_TypedDataSet.GetBSNewID

                    'Post Details
                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, AssetAcID, 1, amt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

                ElseIf ItmTypID = 2 Then 'Stock Items

                    'TODO: Include checking for the Delivered
                    'Save Details
                    SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Cost, amt, taxID, taxAmt, AssetAcID, 1, False, Date.Today(), ttpID)
                    jBSID = m_TypedDataSet.GetBSNewID

                    'Post Details
                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, StockInHID, 1, amt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


                ElseIf ItmTypID = 3 Then 'Non-Stock Items (Company Assets)

                End If

                'Post the Tax
                If TxAmt > 0 Then

                    'Debit Tax control A/C
                    Dim TaxDesc As String = MyItemName & "; Input tax on : " & TaxableAmt

                    Call SaveActPosting(isNew, myJID, TaxDesc, jBSID, jPLID, jNo, dtd, ttpID, 1, 1, TxAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

                End If

                Call ItemsValuation(ItemID, Quantity, Cost, 2, isNew, jBSID, dtd, myJID, 0, jBSID, 0, desc, False)

            End If

            i += 1
        Loop

    End Sub

End Class