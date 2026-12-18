
Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.Data.SqlClient.SqlCommand

Public Class ItemsDialog

#Region "Journal"

    'Journal
    Dim jisNew As Boolean = True
    Dim jmyJID As Integer
    Dim jdtd As Date = Date.Today()
    Dim jjNo As String = "Itm/Open/Bal "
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
    Dim jtblID As Integer = 6
    Dim jtblName As String = "Item"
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

    Dim ValuationID As Integer = 1

#Region "Declaration"

    Private _itemID As Integer

    Dim _PurchTaxID As Integer
    Dim _COGSAcID As Integer
    Dim _SellerID As Integer
    Dim _IncomeAcID As Integer
    Dim _SalesTaxID As Integer
    Dim _PymtID As Integer
    Dim _AssetAcID As Integer
    Dim _BankAcID As Integer

    Dim PurchTaxcount As Integer
    Dim COGSActcount As Integer
    Dim Sellercount As Integer
    Dim IncomeActcount As Integer
    Dim SalesTaxcount As Integer
    Dim Pymtcount As Integer
    Dim AssetActcount As Integer
    Dim BankActcount As Integer


    Dim valPurchTaxID As Integer = 0
    Dim valCOGSAcID As Integer = 0
    Dim valSellerID As Integer = 0
    Dim valIncomeAcID As Integer = 0
    Dim valSalesTaxID As Integer = 0
    Dim valPymtID As Integer = 0
    Dim valAssetAcID As Integer = 0
    Dim valBankAcID As Integer = 0

    Dim StockInHandAc As Integer = 0
    Dim StockInTransAc As Integer = 0

#End Region

#Region "Item Stock"

    Dim Qn As Double = 0
    Dim Rt As Double = 0
    Dim ttp As Double = 16
    Dim isNew As Boolean = True
    Dim acPBSID As Integer = 0
    Dim dtd As Date = Date.Now()
    Dim passedJournalID As Integer = 0
    Dim rtnJID As Integer = 0
    Dim rtnBSID As Integer = 0
    Dim PreVal As Double = 0

    Dim isfrmLoaded As Boolean = False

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

    Public Property ItemID() As Integer
        Get
            Return _itemID
        End Get
        Set(ByVal value As Integer)
            _itemID = value
        End Set
    End Property

    Public Property PurchTaxID() As Integer
        Get
            Return _PurchTaxID
        End Get
        Set(ByVal value As Integer)
            _PurchTaxID = value
        End Set
    End Property

    Public Property COGSAcID() As Integer
        Get
            Return _COGSAcID
        End Get
        Set(ByVal value As Integer)
            _COGSAcID = value
        End Set
    End Property

    Public Property SellerID() As Integer
        Get
            Return _SellerID
        End Get
        Set(ByVal value As Integer)
            _SellerID = value
        End Set
    End Property

    Public Property IncomeAcID() As Integer
        Get
            Return _IncomeAcID
        End Get
        Set(ByVal value As Integer)
            _IncomeAcID = value
        End Set
    End Property

    Public Property SalesTaxID() As Integer
        Get
            Return _SalesTaxID
        End Get
        Set(ByVal value As Integer)
            _SalesTaxID = value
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

    Public Property AssetAcID() As Integer
        Get
            Return _AssetAcID
        End Get
        Set(ByVal value As Integer)
            _AssetAcID = value
        End Set
    End Property

    Public Property BankAcID() As Integer
        Get
            Return _BankAcID
        End Get
        Set(ByVal value As Integer)
            _BankAcID = value
        End Set
    End Property

#End Region

#Region "Declaration"

    Private PassedItmID As Integer
    Dim NewItemID As Integer

    ''' <summary>
    ''' Item Group
    ''' </summary>
    ''' <remarks></remarks>
    Dim OLItmGrpID As Integer
    Dim OLGrpID As Integer
    Dim OLItmInGrp As Integer
    Dim OLItmDescGrp As Integer
    Dim OLItmTaxGrp As Integer
    Dim OLItmQuanGrp As Integer
    Dim OLLastUpdtGrp As Integer


    Dim ItmTypID As Integer
    Dim ItmGrp As Boolean = False

#End Region

#Region "Array Variables"

    Dim myr As Integer = 0
    Dim myc As Integer = 0

    Dim rowGrpCount As Integer = 0
    Dim colGrpCount As Integer = 0

    Dim MyGridArray(myr, myc) As String

#End Region

#Region "Form Load"

    Dim FrmShown As Boolean = False

    Private Sub ItemsDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ItemsDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'MyDataSet.Letter' table. You can move, or remove it, as needed.
        Me.LetterTableAdapter.Fill(Me.MyDataSet.Letter)

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        isfrmLoaded = False

        Call IndexAssignment()
        'Fill Table Adapters

        'Me.ItemTypesBindingSource.Filter = "ItemTypeID <> 2"
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.ItemTypesTableAdapter.Fill(Me.MyDataSet.ItemTypes)
        Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
        Me.ValuationMethodTableAdapter.Fill(Me.MyDataSet.ValuationMethod)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)

        'Filter Accounts
        Me.DialogItemsCOGAcBindingSource.Filter = "AccountTypeID = 13"
        Me.DialogItemsIncomeAcBindingSource.Filter = "AccountTypeID = 9 Or AccountTypeID = 10"
        Me.DialogItemsAssetAcBindingSource.Filter = "AccountTypeID = 14"
        Me.DialogItemsBankAcBindingSource.Filter = "AccountTypeID = 6"
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.DialogItemsItemInGroupBindingSource.Filter = "ItemGroup = 0"
        Me.DialogItemsOnHandTextBox.Text = 0

        If _itemID > 0 Then

            'fill tableadapter 
            Me.DialogItemsItemGroupBindingSource.Filter = "GroupID =" & _itemID.ToString()
            Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
            Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)

            With Me.DialogItemsBindingSource
                .DataSource = MyDataSet
                .DataMember = "Items"
                .Filter = "ItemID = " & _itemID.ToString()
                .ResetBindings(True)
            End With

            Me.DialogItemsTotalValueTextBox.ReadOnly = True
            If _itemID = 38 Then 'Rent collection item; Reserved
                Me.ItemTypeComboBox.Enabled = False
                Me.IncActComboBox.Enabled = False
            End If

        Else

            Me.DialogItemsBindingSource.Filter = " ItemID = " & _itemID
            Me.DialogItemsItemGroupBindingSource.Filter = "GroupID =" & _itemID
            Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
            Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
            Me.ItemTypeComboBox.SelectedIndex = 0

        End If

        Call ItemType()

        'set the ParentItem value to NULL if SubItem checkbox is false
        If Me.DialogItemsSubItemCheckBox.Checked = False Then
            Me.ParentItemIDComboBox.Enabled = False
            Me.ParentItemIDComboBox.SelectedIndex = -1
        Else
            Me.ParentItemIDComboBox.Enabled = True
        End If

        'Call list Procedures
        Call LoadPurchaseTaxList()
        Call LoadCOGSAccountList()
        Call LoadSellerList()
        Call LoadIncomeAccountList()
        Call LoadSalesTaxList()
        Call LoadPymtMethodList()
        Call LoadAssetAccountList()
        Call LoadBankAccountList()
        Call LoadCoAssetAccountList()

        If Me.DialogItemsOnHandTextBox.Text = "" Then Me.DialogItemsOnHandTextBox.Text = 0
        If Me.DialogItemsOnOrderTextBox.Text = "" Then Me.DialogItemsOnOrderTextBox.Text = 0
        If Me.DialogItemsMinTextBox.Text = "" Then Me.DialogItemsMinTextBox.Text = 0
        If Me.DialogItemsMaxTextBox.Text = "" Then Me.DialogItemsMaxTextBox.Text = 0

        Call FormatMe(DialogItemsTotalValueTextBox)
        Call FormatMe(DialogItemsSalePriceTextBox)
        Call FormatMe(DialogItemsCostTextBox)
        Me.ValuationIDComboBox.SelectedIndex = 0

        isfrmLoaded = True

        If Not LoginGroupID = 99 Then
            Me.DialogItemsSaveButton.Enabled = False
            MainMDI.StatusLabel.Text = "Contact System Admin to make any changes...."
        End If
    End Sub

    Private Sub IndexAssignment()

        'Group Item
        Me.OLItmGrpID = Me.DialogItemsItemGroupDataGridItemGroupID.DisplayIndex
        Me.OLGrpID = Me.DialogItemsItemGroupDataGridGroupID.DisplayIndex
        Me.OLItmInGrp = Me.DialogItemsItemGroupDataGridItemInGroupID.DisplayIndex
        Me.OLItmDescGrp = Me.DialogItemsItemGroupDataGridDescription.DisplayIndex
        Me.OLItmTaxGrp = Me.DialogItemsItemGroupDataGridTax.DisplayIndex
        Me.OLItmQuanGrp = Me.DialogItemsItemGroupDataGridQuantity.DisplayIndex
        Me.OLLastUpdtGrp = Me.DialogItemsItemGroupDataGridLastUpdated.DisplayIndex

    End Sub

#End Region

#Region "Items Buttons"

    Private Sub DialogItemsSaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsSaveButton.Click

        'Check the Application Selection
        If Me.ItemTypeComboBox.SelectedValue = 2 And appInventory = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy Inventory to save inventory items!" & vbCrLf & _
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

        If _itemID = 0 Or Me.CloneCheckBox.Checked = True Then
            If CheckItemsNo() = True Then Exit Sub
        End If

        ItmTypID = Me.ItemTypeComboBox.SelectedValue

        'If ItmTypID = 2 Then
        '    If Me.ValuationIDComboBox.SelectedIndex > -1 Then
        '        ValuationID = Me.ValuationIDComboBox.SelectedValue
        '    Else
        '        Media.SystemSounds.Asterisk.Play()
        '        MainMDI.StatusLabel.ForeColor = Color.Red
        '        MainMDI.StatusLabel.Text = "Valuation is required"
        '        Exit Sub
        '    End If
        'Else
        '    ValuationID = 1
        'End If

        ValuationID = 1

        If ItemsValidate() = True Then

            'TODO: Multi-Currency in the Items
            'Set the Multi-Currency Variables in the Items
            ExRate = 1.0
            FCurrencyID = 0

            Call SaveItems()
            Call RefreshItemList()
            Me.Close()

        End If


    End Sub

    Private Sub DialogItemsCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsCancelButton.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

    Private Sub DialogItemsAddPurchaseTaxButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsAddPurchaseTaxButton.Click

        If Me.PurchaseTaxIDComboBox.SelectedIndex > -1 And Me.PurchaseTaxIDComboBox.SelectedIndex < PurchTaxcount Then

            Dim MyID As Integer = GetCurrentPurchaseTaxID()
            Me.PurchTaxID = MyID

            Call EditRecordMessage()

            Dim frm As New TaxDialog

            With frm

                .DataSource = .MyDataSet
                .TaxID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadPurchaseTaxList()

        End If

    End Sub

    Private Sub DialogItemsAddCOGSButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsAddCOGSButton.Click

        If Me.COGSActComboBox.SelectedIndex > -1 And Me.COGSActComboBox.SelectedIndex < COGSActcount Then

            Dim MyID As Integer = GetCurrentCOGSAccountID()
            Me.COGSAcID = MyID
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

            Call LoadCOGSAccountList()

        End If

    End Sub

    Private Sub DialogItemsAddPrefSellerButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsAddPrefSellerButton.Click

        If Me.PrefSellerIDComboBox.SelectedIndex > -1 And Me.PrefSellerIDComboBox.SelectedIndex < Sellercount Then

            Dim MyID As Integer = GetCurrentSellerID()
            Me.SellerID = MyID
            Dim MyTitle As Integer = 0
            Dim MyAct As Integer = 0
            Dim MySellerRow As MainDataSet.ProviderRow
            MySellerRow = MyDataSet.Provider.FindByProviderID(MyID)
            MyTitle = MySellerRow.TitleID
            MyAct = MySellerRow.APID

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

            Call LoadSellerList()

        End If

    End Sub

    Private Sub DialogItemsAddInAcButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsAddInAcButton.Click

        If Me.IncActComboBox.SelectedIndex > -1 And Me.IncActComboBox.SelectedIndex < IncomeActcount Then

            Dim MyID As Integer = GetCurrentIncomeAccountID()
            Me.IncomeAcID = MyID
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

            Call LoadIncomeAccountList()

        End If

    End Sub

    Private Sub DialogItemsAddSalesTaxButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsAddSalesTaxButton.Click

        If Me.SalesTaxComboBox.SelectedIndex > -1 And Me.SalesTaxComboBox.SelectedIndex < SalesTaxcount Then

            Dim MyID As Integer = GetCurrentSalesTaxID()
            Me.SalesTaxID = MyID
            Call EditRecordMessage()

            Dim frm As New TaxDialog

            With frm

                .DataSource = .MyDataSet
                .TaxID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadSalesTaxList()

        End If

    End Sub

    Private Sub DialogItemsAddPymtButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsAddPymtButton.Click

        If Me.PymtMethodIDComboBox.SelectedIndex > -1 And Me.PymtMethodIDComboBox.SelectedIndex < Pymtcount Then

            Dim MyID As Integer = GetCurrentPymtMethodID()
            Me.PymtMethodID = MyID
            Call EditRecordMessage()

            Dim frm As New PaymentMethodDialog

            With frm

                .DataSource = .MyDataSet
                .PymtMethodID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadPymtMethodList()

        End If

    End Sub

    Private Sub DialogItemsAddAssetAcButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsAddAssetAcButton.Click

        If Me.AssetActComboBox.SelectedIndex > -1 And Me.AssetActComboBox.SelectedIndex < AssetActcount Then

            Dim MyID As Integer = GetCurrentAssetAccountID()
            Me.AssetAcID = MyID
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

            Call LoadAssetAccountList()

        End If

    End Sub

    Private Sub DialogItemsAddBankAcButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsAddBankAcButton.Click

        If Me.BankAcIDComboBox.SelectedIndex > -1 And Me.BankAcIDComboBox.SelectedIndex < BankActcount Then

            Dim MyID As Integer = GetCurrentBankAccountID()
            Me.BankAcID = MyID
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

            Call LoadBankAccountList()

        End If

    End Sub

    Private Sub DialogItemsDescButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsDescButton.Click

        If Me.DialogItemsPurchaseDescTextBox.Text <> "" And Me.DialogItemsSalesDescTextBox.Text = "" Then
            Me.DialogItemsSalesDescTextBox.Text = Me.DialogItemsPurchaseDescTextBox.Text
        ElseIf Me.DialogItemsPurchaseDescTextBox.Text = "" And Me.DialogItemsSalesDescTextBox.Text <> "" Then
            Me.DialogItemsPurchaseDescTextBox.Text = Me.DialogItemsSalesDescTextBox.Text
        End If

    End Sub

#End Region

#Region "Items Procedures"

    Private Function ItemsValidate() As Boolean

        If Me.ItemTypeComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            Me.DialogItemsItemTypeIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Item Type ...!"

        ElseIf Me.DialogItemsItemNameTextBox.Text = "" Then
            System.Console.Beep()
            Me.DialogItemsItemNameLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Item Name ...!"
            Me.DialogItemsItemNameTextBox.Focus()

        Else
            ItemsValidate = True
        End If

    End Function

    Private Sub DialogItemsItemNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsItemNameTextBox.TextChanged

        Me.DialogItemsItemNameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
        Me.DialogItemsPurchaseDescTextBox.Text = Me.DialogItemsItemNameTextBox.Text
        Me.DialogItemsSalesDescTextBox.Text = Me.DialogItemsItemNameTextBox.Text

    End Sub

    Private Sub DialogItemsItemTypeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemTypeComboBox.SelectedIndexChanged

        Me.DialogItemsItemTypeIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
        Call ItemType()

    End Sub

    Private Sub DialogItemsSubItemCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsSubItemCheckBox.CheckedChanged

        'set the ParentItem value to NULL if SubItem checkbox is false
        If Me.DialogItemsSubItemCheckBox.Checked = False Then
            Me.ParentItemIDComboBox.Enabled = False
            Me.ParentItemIDComboBox.SelectedValue = 0
        Else
            Me.ParentItemIDComboBox.Enabled = True
        End If

    End Sub

    ''' <summary>
    ''' Procedure to change form layout 
    ''' depending on the Item Type selected
    ''' </summary>
    ''' <remarks></remarks>
    ''' 

    Private Sub ItemType()

        Dim ItemTpyRow As MainDataSet.ItemTypesRow
        Dim ItemTypeID As Integer

        If Me.ItemTypeComboBox.SelectedValue = 5 Then 'Discount
            Me.DialogItemsIncAcIDLabel.Text = "Expense Account:"
        Else 'Other Item Types
            Me.DialogItemsIncAcIDLabel.Text = "Income Account:"
        End If

        Dim myItemTypeID As Integer = 0

        If _itemID = 0 Then

            If FrmShown Then myItemTypeID = Me.ItemTypeComboBox.SelectedValue Else myItemTypeID = 1

        Else
            myItemTypeID = GetFieldVal("Items", "ItemTypeID", "ItemID = " & _itemID)
        End If

        Me.AssetDetailsButton.Visible = False

        Select Case myItemTypeID

            Case 1 'service
                ItmGrp = False
                ' Me.SalePriceTextBox.Location = New Point(310, 132)

                ItemTypeID = 1

                'Hide/show 
                Me.DialogItemsPymtMethodLabel.Visible = True
                Me.PymtMethodIDComboBox.Visible = True
                Me.DialogItemsAddPymtButton.Visible = True
                Me.DialogItemsStockGroupBox.Visible = False
                Me.DialogItemsGrpItemGroupBox.Visible = False

                Me.DialogItemsPurchaseDescTextBox.Visible = False
                Me.DialogItemsPurchaseDescLabel.Visible = False

                Me.DialogItemsPurchaseGroupBox.Visible = False
                Me.DialogItemsSalesGroupBox.Location = New Point(6, 116)
                'Me.DialogItemsSalesGroupBox.Location = New Point(345, 116)

                Me.DialogItemsSalePriceLabel.Text = "Selling Price:"
                'Me.DialogItemsSalePriceTextBox.Size = New Size(196, 20)
                Me.DialogItemsSalePriceTextBox.Size = New Size(219, 20)
                Me.PercentTextBox.Visible = False

                Me.DialogItemsDescButton.Visible = False

                Me.DialogItemsSubItemCheckBox.Visible = True
                Me.DialogItemsSubItemLabel.Visible = True
                Me.ParentItemIDComboBox.Visible = True

                Me.DialogItemsSubContractedCheckBox.Visible = True
                Me.DialogItemsSubContractedLabel.Visible = True

                Me.DialogItemsInclVATLabel.Visible = True
                Me.DialogItemsInclVATCheckBox.Visible = True

                Me.DialogItemsSalePriceLabel.Visible = True
                Me.DialogItemsSalePriceTextBox.Visible = True

                Me.DialogItemsSalesGroupBox.Visible = True

                Me.DialogItemsIncAcIDLabel.Location = New Point(9, 117)
                Me.IncActComboBox.Location = New Point(104, 113)
                Me.DialogItemsAddInAcButton.Location = New Point(302, 113)

                Me.DialogItemsIncAcIDLabel.Visible = True
                Me.IncActComboBox.Visible = True
                Me.DialogItemsAddInAcButton.Visible = True
                Me.DialogItemsSaleTaxIDLabel.Visible = True
                Me.SalesTaxComboBox.Visible = True
                Me.DialogItemsAddSalesTaxButton.Visible = True

                Me.DialogItemsSubContractedLabel.Text = "This service is performed by a sub-contractor, owner or partner"
                'PurchaseGroupBox.Visible = True

                Me.DialogItemsItemNameLabel.Text = "Item Name"

                'ItemType Description
                ItemTpyRow = MyDataSet.ItemTypes.FindByItemTypeID(ItemTypeID)
                Me.DialogItemsDescTextBox.Text = ItemTpyRow.Description

            Case 2 ' stock part

                ItmGrp = False
                ItemTypeID = 2

                'Hide/Show
                Me.DialogItemsSubContractedCheckBox.Visible = False
                Me.DialogItemsSubContractedLabel.Visible = False
                Me.DialogItemsPymtMethodLabel.Visible = False
                Me.PymtMethodIDComboBox.Visible = False
                Me.DialogItemsAddPymtButton.Visible = False
                Me.DialogItemsDepositedToCheckBox.Visible = False
                Me.DialogItemsDepToLabel.Visible = False
                Me.DialogItemsGrpItemGroupBox.Visible = False

                Me.DialogItemsSubItemCheckBox.Visible = True
                Me.DialogItemsSubItemLabel.Visible = True
                Me.ParentItemIDComboBox.Visible = True


                Me.COGSActComboBox.Visible = True
                Me.DialogItemsAddCOGSButton.Visible = True
                Me.DialogItemsCOGSAcIDLabel.Visible = True

                Me.DialogItemsSalesGroupBox.Visible = True
                Me.CoAssetButton.Visible = False
                Me.CoAssetComboBox.Visible = False
                Me.CoAssetLabel.Visible = False

                Me.DialogItemsPurchaseDescTextBox.Visible = True
                Me.DialogItemsPurchaseDescLabel.Visible = True

                Me.DialogItemsInclVATLabel.Visible = True
                Me.DialogItemsInclVATCheckBox.Visible = True

                Me.DialogItemsSalePriceLabel.Visible = True
                Me.DialogItemsSalePriceTextBox.Visible = True

                Me.DialogItemsIncAcIDLabel.Location = New Point(9, 117)
                Me.IncActComboBox.Location = New Point(104, 113)
                Me.DialogItemsAddInAcButton.Location = New Point(302, 113)

                Me.DialogItemsIncAcIDLabel.Visible = True
                Me.IncActComboBox.Visible = True
                Me.DialogItemsAddInAcButton.Visible = True
                Me.DialogItemsSaleTaxIDLabel.Visible = True
                Me.SalesTaxComboBox.Visible = True
                Me.DialogItemsAddSalesTaxButton.Visible = True

                Me.DialogItemsStockGroupBox.Visible = True
                Me.DialogItemsPurchaseGroupBox.Visible = True
                'Me.DialogItemsSalesGroupBox.Location = New Point(6, 116)
                Me.DialogItemsSalesGroupBox.Location = New Point(345, 116)

                Me.DialogItemsSalePriceLabel.Text = "Selling Price:"
                'Me.DialogItemsSalePriceTextBox.Size = New Size(196, 20)
                Me.DialogItemsSalePriceTextBox.Size = New Size(219, 20)
                Me.PercentTextBox.Visible = False

                Me.DialogItemsDescButton.Visible = True
                Me.DialogItemsItemNameLabel.Text = "Item Name"
                Me.BankAcIDComboBox.Visible = False
                Me.DialogItemsAddBankAcButton.Visible = False
                Me.DialogItemsDepositedToLabel.Visible = False

                'ItemType Description
                ItemTpyRow = MyDataSet.ItemTypes.FindByItemTypeID(ItemTypeID)
                Me.DialogItemsDescTextBox.Text = ItemTpyRow.Description
                Me.DialogItemsSalesGroupBox.Visible = False

            Case 3 'Non-Stock Part/Company Assets

                ItmGrp = False
                ItemTypeID = 3
                Me.AssetDetailsButton.Visible = True

                'Hide
                Me.DialogItemsPymtMethodLabel.Visible = False
                Me.PymtMethodIDComboBox.Visible = False
                Me.DialogItemsAddPymtButton.Visible = False
                Me.DialogItemsStockGroupBox.Visible = False
                Me.DialogItemsGrpItemGroupBox.Visible = False

                Me.DialogItemsPurchaseDescTextBox.Visible = True
                Me.DialogItemsPurchaseDescLabel.Visible = True

                Me.DialogItemsPurchaseGroupBox.Visible = True
                Me.DialogItemsSalesGroupBox.Visible = False
                Me.DialogItemsSalesGroupBox.Location = New Point(6, 116)
                Me.DialogItemsSalesGroupBox.Location = New Point(6, 116)
                'Me.DialogItemsSalesGroupBox.Location = New Point(345, 116)

                Me.COGSActComboBox.Visible = False
                Me.DialogItemsAddCOGSButton.Visible = False
                Me.DialogItemsCOGSAcIDLabel.Visible = False

                Me.DialogItemsSalesGroupBox.Visible = False
                Me.CoAssetButton.Visible = True
                Me.CoAssetComboBox.Visible = True
                Me.CoAssetLabel.Visible = True

                Me.CoAssetButton.Location = New Point(297, 139)
                Me.CoAssetComboBox.Location = New Point(99, 139)
                Me.CoAssetLabel.Location = New Point(7, 142)


                Me.DialogItemsSalePriceLabel.Text = "Selling Price:"
                'Me.DialogItemsSalePriceTextBox.Size = New Size(196, 20)
                Me.DialogItemsSalePriceTextBox.Size = New Size(219, 20)
                Me.PercentTextBox.Visible = False


                Me.DialogItemsDescButton.Visible = False

                Me.DialogItemsSubItemCheckBox.Visible = True
                Me.DialogItemsSubItemLabel.Visible = True
                Me.ParentItemIDComboBox.Visible = True

                Me.DialogItemsSubContractedCheckBox.Visible = True
                Me.DialogItemsSubContractedLabel.Visible = True

                Me.DialogItemsInclVATLabel.Visible = True
                Me.DialogItemsInclVATCheckBox.Visible = True

                Me.DialogItemsSalePriceLabel.Visible = True
                Me.DialogItemsSalePriceTextBox.Visible = True

                Me.DialogItemsIncAcIDLabel.Location = New Point(9, 117)
                Me.IncActComboBox.Location = New Point(104, 113)
                Me.DialogItemsAddInAcButton.Location = New Point(302, 113)

                Me.DialogItemsIncAcIDLabel.Visible = True
                Me.IncActComboBox.Visible = True
                Me.DialogItemsAddInAcButton.Visible = True
                Me.DialogItemsSaleTaxIDLabel.Visible = True
                Me.SalesTaxComboBox.Visible = True
                Me.DialogItemsAddSalesTaxButton.Visible = True

                Me.DialogItemsSubContractedLabel.Text = "This item is purchased for and sold to a specific customer: job"

                Me.DialogItemsItemNameLabel.Text = "Item Name"

                'ItemType Description
                ItemTpyRow = MyDataSet.ItemTypes.FindByItemTypeID(ItemTypeID)
                Me.DialogItemsDescTextBox.Text = ItemTpyRow.Description
                Me.DialogItemsStockGroupBox.Visible = True

            Case 4 'Other Charge

                ItmGrp = False
                ItemTypeID = 4
                'Hide
                Me.DialogItemsPymtMethodLabel.Visible = False
                Me.PymtMethodIDComboBox.Visible = False
                Me.DialogItemsAddPymtButton.Visible = False
                Me.DialogItemsStockGroupBox.Visible = False
                Me.DialogItemsGrpItemGroupBox.Visible = False

                Me.DialogItemsPurchaseDescTextBox.Visible = False
                Me.DialogItemsPurchaseDescLabel.Visible = False

                Me.DialogItemsPurchaseGroupBox.Visible = False
                Me.DialogItemsSalesGroupBox.Location = New Point(6, 116)
                'Me.DialogItemsSalesGroupBox.Location = New Point(345, 116)

                Me.DialogItemsSalePriceLabel.Text = "Charge Value:"
                Me.DialogItemsSalePriceTextBox.Size = New Size(196, 20)
                'Me.DialogItemsSalePriceTextBox.Size = New Size(219, 20)
                Me.PercentTextBox.Visible = True

                Me.DialogItemsDescButton.Visible = False

                Me.DialogItemsSalesGroupBox.Visible = True
                Me.DialogItemsSubItemCheckBox.Visible = False
                Me.DialogItemsSubItemLabel.Visible = False
                Me.ParentItemIDComboBox.Visible = False

                Me.DialogItemsSubContractedCheckBox.Visible = False
                Me.DialogItemsSubContractedLabel.Visible = False

                Me.DialogItemsInclVATLabel.Visible = True
                Me.DialogItemsInclVATCheckBox.Visible = True

                Me.DialogItemsSalePriceLabel.Visible = True
                Me.DialogItemsSalePriceTextBox.Visible = True

                Me.DialogItemsIncAcIDLabel.Text = "Income Account:"

                Me.DialogItemsIncAcIDLabel.Location = New Point(9, 117)
                Me.IncActComboBox.Location = New Point(104, 113)
                Me.DialogItemsAddInAcButton.Location = New Point(302, 113)

                Me.DialogItemsIncAcIDLabel.Visible = True
                Me.IncActComboBox.Visible = True
                Me.DialogItemsAddInAcButton.Visible = True
                Me.DialogItemsSaleTaxIDLabel.Visible = True
                Me.SalesTaxComboBox.Visible = True
                Me.DialogItemsAddSalesTaxButton.Visible = True

                Me.DialogItemsSubContractedLabel.Text = "This is a reimbursable charge"

                Me.DialogItemsItemNameLabel.Text = "Item Name"

                'ItemType Description
                ItemTpyRow = MyDataSet.ItemTypes.FindByItemTypeID(ItemTypeID)
                Me.DialogItemsDescTextBox.Text = ItemTpyRow.Description

            Case 5 'Discount

                ItmGrp = False
                ItemTypeID = 5
                Me.DialogItemsPymtMethodLabel.Visible = False
                Me.PymtMethodIDComboBox.Visible = False
                Me.DialogItemsAddPymtButton.Visible = False
                Me.DialogItemsStockGroupBox.Visible = False
                Me.DialogItemsGrpItemGroupBox.Visible = False

                Me.DialogItemsPurchaseDescTextBox.Visible = False
                Me.DialogItemsPurchaseDescLabel.Visible = False

                Me.DialogItemsPurchaseGroupBox.Visible = False
                Me.DialogItemsSalesGroupBox.Location = New Point(6, 116)
                'Me.DialogItemsSalesGroupBox.Location = New Point(345, 116)

                Me.DialogItemsSalePriceLabel.Text = "Discount Value:"
                Me.DialogItemsSalePriceTextBox.Size = New Size(196, 20)
                'Me.DialogItemsSalePriceTextBox.Size = New Size(219, 20)
                Me.PercentTextBox.Visible = True

                Me.DialogItemsDescButton.Visible = False

                Me.DialogItemsSalesGroupBox.Visible = True

                Me.DialogItemsSubItemCheckBox.Visible = False
                Me.DialogItemsSubItemLabel.Visible = False
                Me.ParentItemIDComboBox.Visible = False

                Me.DialogItemsSubContractedCheckBox.Visible = False
                Me.DialogItemsSubContractedLabel.Visible = False

                Me.DialogItemsInclVATLabel.Visible = True
                Me.DialogItemsInclVATCheckBox.Visible = True

                Me.DialogItemsSalePriceLabel.Visible = True
                Me.DialogItemsSalePriceTextBox.Visible = True

                Me.DialogItemsIncAcIDLabel.Location = New Point(9, 117)
                Me.IncActComboBox.Location = New Point(104, 113)
                Me.DialogItemsAddInAcButton.Location = New Point(302, 113)

                Me.DialogItemsIncAcIDLabel.Visible = True
                Me.IncActComboBox.Visible = True
                Me.DialogItemsAddInAcButton.Visible = True
                Me.DialogItemsSaleTaxIDLabel.Visible = False
                Me.SalesTaxComboBox.Visible = False
                Me.DialogItemsAddSalesTaxButton.Visible = False

                Me.DialogItemsItemNameLabel.Text = "Item Name"

                'ItemType Description
                ItemTpyRow = MyDataSet.ItemTypes.FindByItemTypeID(ItemTypeID)
                Me.DialogItemsDescTextBox.Text = ItemTpyRow.Description

            Case 6 'Payment

                ItmGrp = False
                ItemTypeID = 6
                'Hide
                Me.DialogItemsSubContractedCheckBox.Visible = False
                Me.DialogItemsSubContractedLabel.Visible = False

                Me.DialogItemsSalePriceLabel.Visible = False
                Me.DialogItemsSalePriceTextBox.Visible = False

                Me.DialogItemsIncAcIDLabel.Text = "Bank Account:"

                Me.DialogItemsIncAcIDLabel.Location = New Point(9, 87)
                Me.IncActComboBox.Location = New Point(104, 84)
                Me.DialogItemsAddInAcButton.Location = New Point(302, 84)

                Me.DialogItemsIncAcIDLabel.Visible = True
                Me.IncActComboBox.Visible = True
                Me.DialogItemsAddInAcButton.Visible = True

                Me.DialogItemsSaleTaxIDLabel.Visible = False
                Me.SalesTaxComboBox.Visible = False
                Me.DialogItemsAddSalesTaxButton.Visible = False
                Me.DialogItemsPurchaseGroupBox.Visible = False
                Me.DialogItemsSalesGroupBox.Location = New Point(6, 116)
                'Me.DialogItemsSalesGroupBox.Location = New Point(345, 116)
                Me.DialogItemsGrpItemGroupBox.Visible = False
                Me.DialogItemsSalesGroupBox.Visible = False

                Me.DialogItemsSalePriceLabel.Text = "Selling Price:"
                'Me.DialogItemsSalePriceTextBox.Size = New Size(196, 20)
                Me.DialogItemsSalePriceTextBox.Size = New Size(219, 20)
                Me.PercentTextBox.Visible = False

                Me.DialogItemsInclVATLabel.Visible = False
                Me.DialogItemsInclVATCheckBox.Visible = False

                Me.DialogItemsStockGroupBox.Visible = False

                Me.DialogItemsPurchaseDescTextBox.Visible = False
                Me.DialogItemsPurchaseDescLabel.Visible = False

                Me.DialogItemsPurchaseGroupBox.Visible = False
                Me.DialogItemsDescButton.Visible = False


                Me.DialogItemsSubItemCheckBox.Visible = False
                Me.DialogItemsSubItemLabel.Visible = False
                Me.ParentItemIDComboBox.Visible = False

                Me.DialogItemsSubContractedCheckBox.Visible = False
                Me.DialogItemsSubContractedLabel.Visible = False

                Me.DialogItemsPymtMethodLabel.Visible = False
                Me.PymtMethodIDComboBox.Visible = False
                Me.DialogItemsAddPymtButton.Visible = False


                Me.DialogItemsItemNameLabel.Text = "Item Name"

                'ItemType Description
                ItemTpyRow = MyDataSet.ItemTypes.FindByItemTypeID(ItemTypeID)
                Me.DialogItemsDescTextBox.Text = ItemTpyRow.Description
                'Me.ItemsTableAdapter.Dispose()

            Case 7 'Group

                Try

                    ItmGrp = True
                    ItemTypeID = 7
                    'Hide
                    'Call LoadGroupItems()
                    ' Me.ItemsTableAdapter.Fill(Me.ItemDataSet.Items)
                    Me.DialogItemsSubContractedCheckBox.Visible = False
                    Me.DialogItemsSubContractedLabel.Visible = False
                    Me.DialogItemsPymtMethodLabel.Visible = False
                    Me.PymtMethodIDComboBox.Visible = False
                    Me.DialogItemsAddPymtButton.Visible = False
                    Me.DialogItemsGrpItemGroupBox.Visible = True

                    Me.DialogItemsSalePriceLabel.Visible = False
                    Me.DialogItemsSalePriceTextBox.Visible = False
                    Me.DialogItemsIncAcIDLabel.Visible = False

                    Me.COGSActComboBox.Visible = True
                    Me.DialogItemsAddCOGSButton.Visible = True
                    Me.DialogItemsCOGSAcIDLabel.Visible = True

                    Me.DialogItemsSalesGroupBox.Visible = True
                    Me.CoAssetButton.Visible = False
                    Me.CoAssetComboBox.Visible = False
                    Me.CoAssetLabel.Visible = False

                    Me.DialogItemsIncAcIDLabel.Text = "Income Account:"

                    Me.DialogItemsIncAcIDLabel.Location = New Point(9, 117)
                    Me.IncActComboBox.Location = New Point(104, 113)
                    Me.DialogItemsAddInAcButton.Location = New Point(302, 113)

                    Me.IncActComboBox.Visible = False
                    Me.DialogItemsAddInAcButton.Visible = False
                    Me.DialogItemsSaleTaxIDLabel.Visible = False
                    Me.SalesTaxComboBox.Visible = False
                    Me.DialogItemsAddSalesTaxButton.Visible = False
                    Me.DialogItemsPurchaseGroupBox.Visible = False
                    Me.DialogItemsSalesGroupBox.Location = New Point(6, 116)
                    'Me.DialogItemsSalesGroupBox.Location = New Point(345, 116)

                    Me.DialogItemsSalePriceLabel.Text = "Selling Price:"
                    'Me.DialogItemsSalePriceTextBox.Size = New Size(196, 20)
                    Me.DialogItemsSalePriceTextBox.Size = New Size(219, 20)
                    Me.PercentTextBox.Visible = False

                    Me.DialogItemsInclVATLabel.Visible = False
                    Me.DialogItemsInclVATCheckBox.Visible = False

                    Me.DialogItemsStockGroupBox.Visible = False

                    Me.DialogItemsPurchaseDescTextBox.Visible = False
                    Me.DialogItemsPurchaseDescLabel.Visible = False

                    Me.DialogItemsPurchaseGroupBox.Visible = False
                    Me.DialogItemsDescButton.Visible = False

                    Me.DialogItemsSubItemCheckBox.Visible = False
                    Me.DialogItemsSubItemLabel.Visible = False
                    Me.ParentItemIDComboBox.Visible = False

                    Me.DialogItemsSubContractedCheckBox.Visible = False
                    Me.DialogItemsSubContractedLabel.Visible = False

                    Me.DialogItemsItemNameLabel.Text = "Group Name"

                    'ItemType Description
                    ItemTpyRow = MyDataSet.ItemTypes.FindByItemTypeID(ItemTypeID)
                    Me.DialogItemsDescTextBox.Text = ItemTpyRow.Description
                Catch ex As Exception
                    MessageBox.Show(ex.ToString())
                End Try

            Case 8 'Sub-Total

                ItmGrp = False
                ItemTypeID = 8
                'Hide
                Me.DialogItemsPymtMethodLabel.Visible = False
                Me.PymtMethodIDComboBox.Visible = False
                Me.DialogItemsAddPymtButton.Visible = False
                Me.DialogItemsGrpItemGroupBox.Visible = False

                Me.DialogItemsSalePriceLabel.Visible = False
                Me.DialogItemsSalePriceTextBox.Visible = False

                Me.DialogItemsIncAcIDLabel.Text = "Income Account:"

                Me.DialogItemsIncAcIDLabel.Location = New Point(9, 117)
                Me.IncActComboBox.Location = New Point(104, 113)
                Me.DialogItemsAddInAcButton.Location = New Point(302, 113)

                Me.DialogItemsIncAcIDLabel.Visible = False
                Me.IncActComboBox.Visible = False
                Me.DialogItemsAddInAcButton.Visible = False
                Me.DialogItemsSaleTaxIDLabel.Visible = False
                Me.SalesTaxComboBox.Visible = False
                Me.DialogItemsAddSalesTaxButton.Visible = False

                Me.DialogItemsInclVATLabel.Visible = False
                Me.DialogItemsInclVATCheckBox.Visible = False

                Me.DialogItemsStockGroupBox.Visible = False

                Me.DialogItemsPurchaseDescTextBox.Visible = False
                Me.DialogItemsPurchaseDescLabel.Visible = False

                Me.DialogItemsPurchaseGroupBox.Visible = False
                Me.DialogItemsSalesGroupBox.Location = New Point(6, 116)
                'Me.DialogItemsSalesGroupBox.Location = New Point(345, 116)

                Me.DialogItemsSalePriceLabel.Text = "Selling Price:"
                'Me.DialogItemsSalePriceTextBox.Size = New Size(196, 20)
                Me.DialogItemsSalePriceTextBox.Size = New Size(219, 20)
                Me.PercentTextBox.Visible = False

                Me.DialogItemsDescButton.Visible = False

                Me.DialogItemsSubItemCheckBox.Visible = False
                Me.DialogItemsSubItemLabel.Visible = False
                Me.ParentItemIDComboBox.Visible = False

                Me.DialogItemsSubContractedCheckBox.Visible = False
                Me.DialogItemsSubContractedLabel.Visible = False

                Me.DialogItemsItemNameLabel.Text = "Item Name"

                'ItemType Description
                ItemTpyRow = MyDataSet.ItemTypes.FindByItemTypeID(ItemTypeID)
                Me.DialogItemsDescTextBox.Text = ItemTpyRow.Description

        End Select

        Call LoadIncomeAccountList()

    End Sub

    Private Sub GroupItemCheck()

        Try
            Dim j As Integer = 0
            Dim RowCount As Integer = Me.DialogItemsItemGroupDataGridView.RowCount - 1
            'Loop the grid
            Do While j < RowCount

                If Me.DialogItemsItemGroupDataGridView(OLItmInGrp, j).Value Is DBNull.Value Then
                    Exit Do
                    Exit Try
                    Exit Sub
                End If
                If Me.DialogItemsItemGroupDataGridView(OLItmInGrp, j).Value Is Nothing Then
                    Exit Do
                    Exit Try
                    Exit Sub
                End If
                'Nothing is selected or the grid value is Null

                If Me.DialogItemsItemGroupDataGridView(OLItmInGrp, j).Value.ToString() = "" Then
                    'Empty is referenced
                Else

                    If Me.DialogItemsItemGroupDataGridView(OLItmInGrp, j).Value >= 1 Then
                        Dim ItmID = Me.DialogItemsItemGroupDataGridView(OLItmInGrp, j).Value
                        Dim ItemInGpRow As MainDataSet.ItemsRow
                        ItemInGpRow = MyDataSet.Items.FindByItemID(ItmID)
                        If ItemInGpRow Is Nothing Then
                            Exit Do
                            Exit Try
                            Exit Sub
                        End If
                        Dim ItmTax = ItemInGpRow.PurchaseTaxID
                        Me.DialogItemsItemGroupDataGridView(OLItmTaxGrp, j).Value = ItmTax
                        Me.DialogItemsItemGroupDataGridView(OLItmDescGrp, j).Value = ItmID

                    End If

                End If
                j += 1
            Loop


        Catch ex As Exception
            MessageBox.Show("Problem " & ex.ToString(), "Problem")
        End Try

    End Sub

    ''' <summary>
    ''' Procedure to save Items
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SaveItems()

        'Call procedure to get the selected IDs
        Call GetCurrentIDs()

        Dim ItemTyp As String = Me.ItemTypeComboBox.Text
        Dim ItemNam As String = Me.DialogItemsItemNameTextBox.Text
        ItmTypID = Me.ItemTypeComboBox.SelectedValue

        If ItmTypID = 7 Then 'Group Item

            rowGrpCount = Me.DialogItemsItemGroupDataGridView.RowCount - 1
            colGrpCount = Me.DialogItemsItemGroupDataGridView.ColumnCount
            'Gather the values from the Grid
            If rowGrpCount > 0 Then

                Dim j As Integer = 0

                'Re dimension the array and populate values from grid
                ReDim MyGridArray(rowGrpCount - 1, colGrpCount)

                'Loop for the rows
                For myr = 0 To rowGrpCount - 1

                    'Loop for the columns
                    For myc = 0 To colGrpCount - 1

                        If myc = 1 Then
                            MyGridArray(myr, myc) = _itemID
                        Else
                            'Assign the values from the Grid to the Array
                            MyGridArray(myr, myc) = Me.DialogItemsItemGroupDataGridView(myc, j).Value

                        End If
                        Dim Test = MyGridArray(myr, myc)
                    Next
                    'Move to the next row of the Grid
                    j += 1
                Next

            End If

        End If

        FCurrencyID = 0
        ExRate = 1.0

        Call FormatMe(DialogItemsTotalValueTextBox)
        Call FormatMe(DialogItemsSalePriceTextBox)
        Call FormatMe(DialogItemsCostTextBox)

        If Me.CloneCheckBox.Checked = True Or _itemID = 0 Then
            If ItmTypID = 2 Then
                Call CreateStockInHandAc()
                Call CreateStockInTransAc()
            End If
        End If

        If Me.DialogItemsOnHandTextBox.Text = "" Then Me.DialogItemsOnHandTextBox.Text = 0.0
        If Me.DialogItemsOnOrderTextBox.Text = "" Then Me.DialogItemsOnOrderTextBox.Text = 0.0
        If Me.DialogItemsMinTextBox.Text = "" Then Me.DialogItemsMinTextBox.Text = 0.0
        If Me.DialogItemsMaxTextBox.Text = "" Then Me.DialogItemsMaxTextBox.Text = 0.0

        Qn = Me.DialogItemsOnHandTextBox.Text
        Rt = Me.DialogItemsCostTextBox.Text
        rtnOBValID = Me.ValuationIDComboBox.SelectedValue

        StockActID = StockInHandAc

        'Populate values to save opening balance to the journal
        JournDate = Date.Now()
        OBJournNoGen = "Itm/Open/Bal "
        _OBTransType = 16

        JournTableName = "Item"
        JournTableID = 6
        JournAccountID1 = StockActID 'Stock Account
        JournAccountID2 = 2 'Equity account
        JournMemo = ItemNam & " Opening balance as on " & Date.Now()
        _OBJCrDrID = 1
        JournAmount = Me.DialogItemsTotalValueTextBox.Text
        _OBPosting = True
        _OBClosedFY = False
        JFYClosed = False

        jactID = StockActID 'Stock Account

        '#########################################################################
        'get a new instance of the 'TypedDataSet'
        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset

        Try

            With m_TypedDataSet

                'Item Information

                .ItemItemTypeID = ItmTypID
                .ItemItemName = Me.DialogItemsItemNameTextBox.Text
                .ItemItemCode = Me.ItemCodeTextBox.Text
                .ItemSubItem = Me.DialogItemsSubItemCheckBox.Checked()
                .ItemParentItemID = Me.ParentItemIDComboBox.SelectedValue
                .ItemSubContracted = Me.DialogItemsSubContractedCheckBox.Checked

                'Get the Stock Accounts
                .ItemStockInHandID = StockInHandAc
                .ItemStockInTransID = StockInTransAc

                'Purchase Information
                If Me.DialogItemsPurchaseDescTextBox.Visible = True Then
                    .ItemPurchaseDesc = Me.DialogItemsPurchaseDescTextBox.Text
                Else
                    .ItemPurchaseDesc = Me.DialogItemsSalesDescTextBox.Text
                End If
                .ItemCost = Me.DialogItemsCostTextBox.Text
                .ItemCOGSAcID = valCOGSAcID

                If Me.PurchaseTaxIDComboBox.Visible = True Then
                    .ItemPurchaseTaxID = valPurchTaxID

                Else
                    .ItemPurchaseTaxID = 1
                End If
                If Me.PrefSellerIDComboBox.Visible = True Then
                    .ItemPrefSellerID = valSellerID
                End If

                'Sales Information
                If Me.DialogItemsSalesDescTextBox.Visible = True Then
                    .ItemSalesDesc = Me.DialogItemsSalesDescTextBox.Text
                Else
                    .ItemSalesDesc = Me.DialogItemsPurchaseDescTextBox.Text
                End If
                .ItemSalePrice = Me.DialogItemsSalePriceTextBox.Text
                .ItemIncAcID = valIncomeAcID

                If Me.SalesTaxComboBox.Visible = True Then
                    .ItemSaleTaxID = valSalesTaxID
                Else
                    .ItemSaleTaxID = 1
                End If

                .ItemPymtMethodID = valPymtID

                'Stock Information
                .ItemAssetAcID = valAssetAcID

                .ItemTotalValue = Me.DialogItemsTotalValueTextBox.Text
                .ItemValuationID = ValuationID
                .ItemOnHand = Me.DialogItemsOnHandTextBox.Text
                .ItemOnOrder = Me.DialogItemsOnOrderTextBox.Text
                .ItemMin = Me.DialogItemsMinTextBox.Text
                .ItemMax = Me.DialogItemsMaxTextBox.Text
                .ItemBankAcID = valBankAcID
                .ItemDepositedTo = Me.DialogItemsDepositedToCheckBox.Checked

                'Other Information
                .ItemInclVAT = Me.DialogItemsInclVATCheckBox.Checked
                .ItemInActive = Me.DialogItemsInActiveCheckBox.Checked
                .ItemItemDetails = ItemNam & " - [" & ItemTyp & "]"
                .ItemGroupItem = ItmGrp
                .ItemLastUpdated = Date.Now()


                If Me.CloneCheckBox.Checked = True Then
                    'this is a clone
                    _itemID = 0
                End If

                'check if it is a new record or edit
                If _itemID = 0 Then

                    _JournActID = 0

                    Call AddMessage()

                    'start to save the rows of the dgv

                    'call the save procedure
                    Call .ItemsCreate()

                    PassedItmID = .GetItemNewID()
                    rtnOBItmID = 0
                    rtnOBItmID = PassedItmID
                    NewItemID = PassedItmID
                    JournNameID = NewItemID

                    'Code to save opening balance for the stock-part items
                    If Me.ItemTypeComboBox.SelectedValue = 2 Or Me.ItemTypeComboBox.SelectedValue = 3 Then
                        rtnOBJD = 0

                        If JournAmount > 0 Then
                            Call CreateDeposits(JournMemo, JournAmount)
                        End If

                        passedJournalID = rtnOBJD
                        'Update Stock Table
                        Call ItemsValuation(rtnOBItmID, Qn, Rt, ttp, isNew, acPBSID, dtd, passedJournalID, rtnJID, rtnBSID, PreVal, JournMemo, False)

                    End If


                    If Me.ItemTypeComboBox.SelectedValue = 7 Then

                        Call SaveItemGroup(PassedItmID)

                    End If



                    '###############*********Editing**********####################
                Else 'Editing
                    Try
                        .ItemItemID = _itemID

                        Call .ItemsEdit()

                        PassedItmID = .ItemItemID

                    Catch ex As Exception
                        MessageBox.Show("Items Edit Error: " & ex.ToString())
                    End Try
                    '*********** End main Item edit *****************

                    If Me.ItemTypeComboBox.SelectedValue = 7 Then

                        PassedItmID = .ItemItemID
                        Call SaveItemGroup(PassedItmID)

                    End If

                    'Code to save opening balance for the stock-part items
                    If Me.ItemTypeComboBox.SelectedValue = 2 Then
                        _JournActID = 0

                        If con.State = ConnectionState.Closed Then
                            con.Open() 'Open connection
                        End If

                        Dim dr As OleDbDataReader

                        Dim checkActJourn As New OleDbCommand("SELECT Journal.JournalID, Journal.JournalNo FROM Journal INNER JOIN Items ON Journal.NameID = Items.ItemID WHERE Journal.Opening = 1 AND Journal.TableID = 6 AND Journal.NameID =" & _itemID, con)
                        dr = checkActJourn.ExecuteReader()

                        Do While dr.Read()
                            _JournActID = dr("JournalID")
                            OBJournNo = dr("JournalNo")
                        Loop
                        dr.Close() 'close the dr
                        ' MessageBox.Show("_JournActID  for the Items Opening Bal = " & _JournActID)
                        con.Close() 'Close connection

                    End If

                End If

            End With

        Catch ex As Exception
            MessageBox.Show("Problem creating Items: " & ex.Message)
        End Try

    End Sub

    Private Sub CreateStockInHandAc()

        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset

        Dim MyRow As MainDataSet.AccountsRow

        MyRow = MyDataSet.Accounts.NewAccountsRow()

        With MyRow

            .AccountNo = "0000"
            .Account = Me.DialogItemsItemNameTextBox.Text & " Stock In Hand"
            .Description = Me.DialogItemsItemNameTextBox.Text & " Stock In Hand"
            .AccountTypeID = 14 'Stock Account Type
            .SubAccount = False
            .MainAccount = 0
            .Active = True
            .BankAcNo = 0
            .Bank = "Stock"
            .OpeningBal = 0.0
            .BalDate = Date.Now()
            .Notes = "Stock in Hand"
            .TaxID = 1
            .Foreign = False
            .CurrencyID = 0
            .ExchangeRate = 1.0
            .LastEdited = Date.Now()

            .CompanyID = MyCompanyID

        End With

        MyDataSet.Accounts.AddAccountsRow(MyRow)
        Me.AccountsTableAdapter.Update(Me.MyDataSet)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        StockInHandAc = m_TypedDataSet.GetAccountNewID() 'Get the New ID

    End Sub

    Private Sub CreateStockInTransAc()

        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset

        Dim MyRow As MainDataSet.AccountsRow

        MyRow = MyDataSet.Accounts.NewAccountsRow()

        With MyRow

            .AccountNo = "0000"
            .Account = Me.DialogItemsItemNameTextBox.Text & " Stock In Transit"
            .Description = Me.DialogItemsItemNameTextBox.Text & " Stock In Transit"
            .AccountTypeID = 14 'Stock Account Type
            .SubAccount = False
            .MainAccount = 0
            .Active = True
            .BankAcNo = 0
            .Bank = "Stock"
            .OpeningBal = 0.0
            .BalDate = Date.Now()
            .Notes = "Stock In Transit"
            .TaxID = 1
            .Foreign = False
            .CurrencyID = 0
            .ExchangeRate = 1.0
            .LastEdited = Date.Now()

            .CompanyID = MyCompanyID

        End With

        MyDataSet.Accounts.AddAccountsRow(MyRow)
        Me.AccountsTableAdapter.Update(Me.MyDataSet)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        StockInTransAc = m_TypedDataSet.GetAccountNewID() 'Get the New ID

    End Sub


    Private Sub CreateDeposits(ByVal MyPassMemo As String, ByVal MyAmt As Double)

        Dim MyPassAmt As Double = 0

        MyPassAmt = MyAmt

        Dim MyPassAmtDue As Double = MyPassAmt
        If MyPassAmtDue < 0 Then MyPassAmtDue = 0.0

        jjNo = "Itm/Open/Bal "
        jttpID = 16 'capitalisation

        jtAmt = MyPassAmt
        jnameID = jtenID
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


        Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)
        'Cr Capital: Increases capital
        jactID = 2 'Capital Account
        Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)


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


    ''' <summary>
    ''' Populate the current IDs 
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetCurrentIDs()

        If Me.PurchaseTaxIDComboBox.SelectedIndex > -1 And Me.PurchaseTaxIDComboBox.SelectedIndex < PurchTaxcount Then
            valPurchTaxID = GetCurrentPurchaseTaxID()
        End If

        If Me.COGSActComboBox.SelectedIndex > -1 And Me.COGSActComboBox.SelectedIndex < COGSActcount Then
            valCOGSAcID = GetCurrentCOGSAccountID()
        End If

        If Me.PrefSellerIDComboBox.SelectedIndex > -1 And Me.PrefSellerIDComboBox.SelectedIndex < Sellercount Then
            valSellerID = GetCurrentSellerID()
        End If

        If Me.IncActComboBox.SelectedIndex > -1 And Me.IncActComboBox.SelectedIndex < IncomeActcount Then
            valIncomeAcID = GetCurrentIncomeAccountID()
        End If

        If Me.SalesTaxComboBox.SelectedIndex > -1 And Me.SalesTaxComboBox.SelectedIndex < SalesTaxcount Then
            valSalesTaxID = GetCurrentSalesTaxID()
        End If

        If Me.PymtMethodIDComboBox.SelectedIndex > -1 And Me.PymtMethodIDComboBox.SelectedIndex < Pymtcount Then
            valPymtID = GetCurrentPymtMethodID()
        End If

        If Me.AssetActComboBox.SelectedIndex > -1 And Me.AssetActComboBox.SelectedIndex < AssetActcount Then
            valAssetAcID = GetCurrentAssetAccountID()
        End If

        If Me.BankAcIDComboBox.SelectedIndex > -1 And Me.BankAcIDComboBox.SelectedIndex < BankActcount Then
            valBankAcID = GetCurrentBankAccountID()
        End If

        If Me.CoAssetComboBox.SelectedIndex > -1 And Me.CoAssetComboBox.SelectedIndex < AssetActcount And Me.ItemTypeComboBox.SelectedValue = 3 Then
            valAssetAcID = GetCurrentCoAssetAccountID()
        End If

    End Sub

    ''' <summary>
    ''' Procedure to save Item Group
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub OldSaveItemGroup(ByVal passedItemID As Integer)

        'reset i
        i = 0
        'check how many rows exist, -1 coz there is a blank trailing row
        Dim rowCount As Integer = Me.DialogItemsItemGroupDataGridView.RowCount - 1


        'get a new instance of the 'TypedDataSet'
        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset

        With m_TypedDataSet

            Try

                'assign control values to the property methods
                .ItemItemID = passedItemID
                .ItemLastUpdated = Date.Now()

            Catch ex As Exception
                MessageBox.Show("Problem assigning Item group values to variables: " & ex.Message, "Values Assignment!")
            End Try

            If _itemID = 0 Then 'it is a new record, add

                Try
                    i = 0
                    Do While i < rowCount 'i is rowIndex

                        'Me.DialogItemsItemGroupDataGridView(OLGrpID, i).Value = passedItemID
                        '.ItemGPItemGrpID = Me.DialogItemsItemGroupDataGridView(OLItmGrpID, i).Value
                        .ItemGPItemInGrpID = Me.DialogItemsItemGroupDataGridView(OLItmInGrp, i).Value
                        .ItemGPTaxID = Me.DialogItemsItemGroupDataGridView(OLItmTaxGrp, i).Value
                        .ItemGPQuantity = Me.DialogItemsItemGroupDataGridView(OLItmQuanGrp, i).Value


                        Call .ItemsGroupAdd()

                        i += 1
                    Loop
                    'reset i for use in subsequent codes
                    i = 0
                Catch ex As Exception
                    MessageBox.Show("Error updating Item Group: " & ex.Message)
                End Try


            Else ' it is an existing record, edit

                Try


                    Do While i < rowCount 'i is rowIndex
                        Me.DialogItemsItemGroupDataGridView(OLGrpID, i).Value = passedItemID

                        i += 1
                    Loop
                    'implement simple save procedure; 
                    'this takes care of and saves any new/deleted rows, and provides proper ID for the ActPosting
                    Me.Validate()
                    Me.DialogItemsItemGroupBindingSource.EndEdit()
                    Me.ItemGroupTableAdapter.Update(Me.MyDataSet.ItemGroup)

                    'reset i for use in subsequent codes
                    i = 0
                Catch ex As Exception
                    MessageBox.Show("Error updating Item Group: " & ex.Message)
                End Try


            End If

        End With

    End Sub

    ''' <summary>
    ''' Procedure to save Item Group Grid
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SaveItemGroup(ByVal passedItemID As Integer)

        Try

            'Me.DialogItemsBindingSource.Filter = " ItemID = " & passedItemID
            'Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
            'Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)

            'Loop for the rows
            Dim frm As New ItemsList
            frm.ItemGroupTableAdapter.Fill(frm.MyDataSet.ItemGroup)
            frm.ItemsTableAdapter.Fill(frm.MyDataSet.Items)

            For myr = 0 To rowGrpCount - 1

                Dim _NewRec As Boolean = True
                Dim GrpSave As MainDataSet.ItemGroupRow

                If _itemID = 0 Then
                    _NewRec = True
                    GrpSave = frm.MyDataSet.ItemGroup.NewItemGroupRow()
                Else
                    Dim Val = MyGridArray(myr, 0)
                    Dim MyArray As Array = frm.MyDataSet.ItemGroup.Select("ItemGroupID =" & MyGridArray(myr, 0))
                    If MyArray.Length <> 0 Then
                        _NewRec = False
                        GrpSave = frm.MyDataSet.ItemGroup.FindByItemGroupID(MyGridArray(myr, 0))
                    Else 'New row is added while editing
                        _NewRec = True
                        GrpSave = frm.MyDataSet.ItemGroup.NewItemGroupRow()
                    End If
                End If

                With GrpSave

                    If _NewRec = False Then
                        .BeginEdit()
                    End If

                    .GroupID = passedItemID
                    .itemInGroupID = MyGridArray(myr, 2)
                    .Tax = MyGridArray(myr, 3)
                    .Description = MyGridArray(myr, 4)
                    .Quantity = MyGridArray(myr, 5)
                    .LastUpdated = Date.Now()

                    If _NewRec = False Then
                        .EndEdit()
                    End If

                End With

                If _NewRec = True Then
                    frm.MyDataSet.ItemGroup.AddItemGroupRow(GrpSave)
                End If
                'Commit the record permanent to the Database
                frm.ItemGroupTableAdapter.Update(frm.MyDataSet)

            Next 'Move to the next row of the Grid

        Catch ex As Exception
            MessageBox.Show("Error Updating Group Item Details: " & ex.Message)
        End Try


    End Sub

    Private Sub DialogItemsItemGroupDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles DialogItemsItemGroupDataGridView.CellBeginEdit

        Me.DialogItemsItemGroupDataGridView.CurrentRow.Cells(OLLastUpdtGrp).Value = Date.Now()
        Me.DialogItemsItemGroupDataGridView.CurrentRow.Cells(OLGrpID).Value = _itemID
        Call GroupItemCheck()

    End Sub

    Private Sub DialogItemsItemGroupDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogItemsItemGroupDataGridView.CellClick

        Me.DialogItemsItemGroupDataGridView.CurrentRow.Cells(OLLastUpdtGrp).Value = Date.Now()
        Me.DialogItemsItemGroupDataGridView.CurrentRow.Cells(OLGrpID).Value = _itemID
        Call GroupItemCheck()
        'MDIAccounts.MainStatusLabel.ForeColor = Color.Black
        'MDIAccounts.MainStatusLabel.Text = "Status"

    End Sub

    Private Sub DialogItemsItemGroupDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogItemsItemGroupDataGridView.CellContentClick

    End Sub

    Private Sub DialogItemsItemGroupDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogItemsItemGroupDataGridView.CellEnter

        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogItemsItemGroupDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DialogItemsItemGroupDataGridView.CellLeave

        Me.DialogItemsItemGroupDataGridView.CurrentRow.Cells(OLLastUpdtGrp).Value = Date.Now()
        Me.DialogItemsItemGroupDataGridView.CurrentRow.Cells(OLGrpID).Value = _itemID
        Call GroupItemCheck()
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogItemsItemGroupDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DialogItemsItemGroupDataGridView.DataError

    End Sub

#End Region

#Region "Load List"

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadPurchaseTaxList()

        Dim item As ListItem 'this is a class file
        PurchTaxcount = 0

        Dim myRow As MainDataSet.TaxCodeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)

            Me.PurchaseTaxIDComboBox.Items.Clear()
            Me.PurchaseTaxIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.TaxCode

                item = New ListItem(myRow.ShortCode.Trim, myRow.TaxID)

                PurchTaxcount += 1

                If myRow.TaxID = _PurchTaxID Then
                    selIndex = PurchTaxcount
                End If


                Me.PurchaseTaxIDComboBox.Items.Add(item)

            Next

            Me.PurchaseTaxIDComboBox.Items.Add("   - - -   ")
            Me.PurchaseTaxIDComboBox.Items.Add("Add a new Tax...")
            Me.PurchaseTaxIDComboBox.EndUpdate()

            If _PurchTaxID > 0 Then
                Me.PurchaseTaxIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.PurchaseTaxIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Tax", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentPurchaseTaxID() As Integer
        If Me.PurchaseTaxIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.PurchaseTaxIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadCOGSAccountList()

        Dim item As ListItem 'this is a class file
        Dim str As String
        COGSActcount = 0
        Dim myRow As MainDataSet.AccountsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.COGSActComboBox.Items.Clear()
            Me.COGSActComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Accounts

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.Account.Trim.Length > 0 And myRow.AccountTypeID = 13 Then
                    str = " - " & myRow.AccountNo.Trim

                    ' Add item to combobox
                    item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                    COGSActcount += 1

                    If myRow.AccountID = _COGSAcID Then
                        selIndex = COGSActcount
                    End If


                    Me.COGSActComboBox.Items.Add(item)

                End If

            Next

            Me.COGSActComboBox.Items.Add("   - - -   ")
            Me.COGSActComboBox.Items.Add("Add a new Account...")
            Me.COGSActComboBox.EndUpdate()

            If _COGSAcID > 0 Then
                Me.COGSActComboBox.SelectedIndex = selIndex - 1
            Else
                Me.COGSActComboBox.SelectedIndex = 0
                '  Me.COGSActComboBox.Text = "-Select Account-"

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
    Private Function GetCurrentCOGSAccountID() As Integer
        If Me.COGSActComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.COGSActComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadSellerList()

        Dim item As ListItem 'this is a class file
        Sellercount = 0
        Dim myRow As MainDataSet.EmployeeRow

        Try

            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

            Me.PrefSellerIDComboBox.Items.Clear()
            Me.PrefSellerIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Dim Nam As String = ""
            Dim Snam As String = ""
            Dim Fnam As String = ""
            Dim Mnam As String = ""
            Dim CoNam As String = ""

            For Each myRow In Me.MyDataSet.Employee.Select("isSupplier = True")

                Nam = ""
                Snam = ""
                Fnam = ""
                Mnam = ""
                CoNam = ""

                ' we want to display both the shortname and 
                ' the longname as a single item
                If Not myRow.IsSurnameNull Then Snam = myRow.Surname.Trim
                If Not myRow.IsFirstNameNull Then Fnam = myRow.FirstName.Trim
                ' If Not myRow.IsMiddleNameNull Then Mnam = myRow.MiddleName.Trim
                If Not myRow.IsCompanyIDNull Then CoNam = myRow.CompanyName.Trim
                If CoNam.Length > 0 Then Nam = CoNam Else Nam = Fnam & " " & Snam & " " & Mnam

                ' Add item to combobox
                item = New ListItem(Nam, myRow.EmployeeID)

                Sellercount += 1

                If myRow.EmployeeID = _SellerID Then
                    selIndex = Sellercount
                End If


                Me.PrefSellerIDComboBox.Items.Add(item)


            Next

            Me.PrefSellerIDComboBox.Items.Add("   - - -   ")
            Me.PrefSellerIDComboBox.Items.Add("Add a new Supplier...")
            Me.PrefSellerIDComboBox.EndUpdate()

            If _SellerID > 0 Then
                Me.PrefSellerIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.PrefSellerIDComboBox.SelectedIndex = -1
                Me.PrefSellerIDComboBox.Text = "-Select Supplier-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Supplier", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Payee
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentSellerID() As Integer
        If Me.PrefSellerIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.PrefSellerIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadIncomeAccountList()

        Dim item As ListItem 'this is a class file
        Dim str As String
        Dim ItmTyp As Integer = Me.ItemTypeComboBox.SelectedValue
        Dim SelItmTyp1 As Integer
        Dim SelItmTyp2 As Integer
        IncomeActcount = 0
        Dim myRow As MainDataSet.AccountsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.IncActComboBox.Items.Clear()
            Me.IncActComboBox.BeginUpdate()

            Dim selIndex As Integer = 0
            If ItmTyp = 5 Then 'Discount
                SelItmTyp1 = 11
                SelItmTyp2 = 12
            ElseIf ItmTyp = 6 Then 'Payment
                SelItmTyp1 = 6
                SelItmTyp2 = 6
            Else 'Other Item Types
                SelItmTyp1 = 9
                SelItmTyp2 = 10
            End If

            For Each myRow In Me.MyDataSet.Accounts.Select("AccountID <> 53")

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.Account.Trim.Length > 0 And myRow.CompanyID = MyCompanyID AndAlso (myRow.AccountTypeID = SelItmTyp1 Or myRow.AccountTypeID = SelItmTyp2) Then
                    str = " - " & myRow.AccountNo.Trim

                    ' Add item to combobox
                    item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                    IncomeActcount += 1

                    If myRow.AccountID = _IncomeAcID Then
                        selIndex = IncomeActcount
                    End If


                    Me.IncActComboBox.Items.Add(item)

                End If

            Next

            Me.IncActComboBox.Items.Add("   - - -   ")
            Me.IncActComboBox.Items.Add("Add a new Account...")
            Me.IncActComboBox.EndUpdate()

            If _IncomeAcID > 0 Then
                Me.IncActComboBox.SelectedIndex = selIndex - 1
            Else
                Me.IncActComboBox.SelectedIndex = 0
                '  Me.IncActComboBox.Text = "-Select Account-"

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
    Private Function GetCurrentIncomeAccountID() As Integer
        If Me.IncActComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.IncActComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadSalesTaxList()

        Dim item As ListItem 'this is a class file
        SalesTaxcount = 0

        Dim myRow As MainDataSet.TaxCodeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)

            Me.SalesTaxComboBox.Items.Clear()
            Me.SalesTaxComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.TaxCode

                item = New ListItem(myRow.ShortCode.Trim, myRow.TaxID)

                SalesTaxcount += 1

                If myRow.TaxID = _SalesTaxID Then
                    selIndex = SalesTaxcount
                End If


                Me.SalesTaxComboBox.Items.Add(item)

            Next

            Me.SalesTaxComboBox.Items.Add("   - - -   ")
            Me.SalesTaxComboBox.Items.Add("Add a new Tax...")
            Me.SalesTaxComboBox.EndUpdate()

            If _SalesTaxID > 0 Then
                Me.SalesTaxComboBox.SelectedIndex = selIndex - 1
            Else
                Me.SalesTaxComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Tax", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentSalesTaxID() As Integer
        If Me.SalesTaxComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.SalesTaxComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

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

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadAssetAccountList()

        Dim item As ListItem 'this is a class file
        Dim str As String
        AssetActcount = 0
        Dim myRow As MainDataSet.AccountsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.AssetActComboBox.Items.Clear()
            Me.AssetActComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Accounts

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.Account.Trim.Length > 0 And myRow.AccountTypeID = 14 And myRow.AccountID <> 6 Then
                    str = " - " & myRow.AccountNo.Trim

                    ' Add item to combobox
                    item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                    AssetActcount += 1

                    If myRow.AccountID = _AssetAcID Then
                        selIndex = AssetActcount
                    End If


                    Me.AssetActComboBox.Items.Add(item)

                End If

            Next

            Me.AssetActComboBox.Items.Add("   - - -   ")
            Me.AssetActComboBox.Items.Add("Add a new Account...")
            Me.AssetActComboBox.EndUpdate()

            If _AssetAcID > 0 Then
                Me.AssetActComboBox.SelectedIndex = selIndex - 1
            Else
                Me.AssetActComboBox.SelectedIndex = 0
                '  Me.AssetActComboBox.Text = "-Select Account-"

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
    Private Function GetCurrentAssetAccountID() As Integer
        If Me.AssetActComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.AssetActComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadCoAssetAccountList()

        Dim item As ListItem 'this is a class file
        Dim str As String
        AssetActcount = 0
        Dim myRow As MainDataSet.AccountsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.CoAssetComboBox.Items.Clear()
            Me.CoAssetComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Accounts

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.Account.Trim.Length > 0 AndAlso (myRow.AccountTypeID = 1 Or myRow.AccountTypeID = 2) Then
                    str = " - " & myRow.AccountNo.Trim

                    ' Add item to combobox
                    item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                    AssetActcount += 1

                    If myRow.AccountID = _AssetAcID Then
                        selIndex = AssetActcount
                    End If


                    Me.CoAssetComboBox.Items.Add(item)

                End If

            Next

            Me.CoAssetComboBox.Items.Add("   - - -   ")
            Me.CoAssetComboBox.Items.Add("Add a new Account...")
            Me.CoAssetComboBox.EndUpdate()

            If _AssetAcID > 0 Then
                Me.CoAssetComboBox.SelectedIndex = selIndex - 1
            Else
                Me.CoAssetComboBox.SelectedIndex = 0
                ' Me.CoAssetComboBox.Text = "-Select Account-"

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
    Private Function GetCurrentCoAssetAccountID() As Integer
        If Me.CoAssetComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.CoAssetComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadBankAccountList()

        Dim item As ListItem 'this is a class file
        Dim str As String
        BankActcount = 0
        Dim myRow As MainDataSet.AccountsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.BankAcIDComboBox.Items.Clear()
            Me.BankAcIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Accounts

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.Account.Trim.Length > 0 And myRow.AccountTypeID = 6 Then
                    str = " - " & myRow.AccountNo.Trim

                    ' Add item to combobox
                    item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                    BankActcount += 1

                    If myRow.AccountID = _BankAcID Then
                        selIndex = BankActcount
                    End If


                    Me.BankAcIDComboBox.Items.Add(item)

                End If

            Next

            Me.BankAcIDComboBox.Items.Add("   - - -   ")
            Me.BankAcIDComboBox.Items.Add("Add a new Account...")
            Me.BankAcIDComboBox.EndUpdate()

            If _BankAcID > 0 Then
                Me.BankAcIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.BankAcIDComboBox.SelectedIndex = 0
                ' Me.BankAcIDComboBox.Text = "-Select Account-"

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
    Private Function GetCurrentBankAccountID() As Integer
        If Me.BankAcIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.BankAcIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

#Region "Data Entry Fields "

    Private Sub DialogItemsPurchaseTaxIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchaseTaxIDComboBox.SelectedIndexChanged

        If Me.PurchaseTaxIDComboBox.SelectedIndex = PurchTaxcount Then
            Me.PurchaseTaxIDComboBox.SelectedIndex = -1
            Me.PurchaseTaxIDComboBox.Text = "-Select Tax-"

        ElseIf Me.PurchaseTaxIDComboBox.SelectedIndex = PurchTaxcount + 1 Then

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

            Call LoadPurchaseTaxList()

        End If

    End Sub

    Private Sub COGSActComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles COGSActComboBox.SelectedIndexChanged

        If Me.COGSActComboBox.SelectedIndex = COGSActcount Then
            Me.COGSActComboBox.SelectedIndex = -1
            Me.COGSActComboBox.Text = "-Select Account-"

        ElseIf Me.COGSActComboBox.SelectedIndex = COGSActcount + 1 Then

            Call AddMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = 0
                '.AccountTypeBindingSource.Filter = "AccountTypeID = 13"
                .AccountTypeID = 13
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadCOGSAccountList()

        End If

    End Sub

    Private Sub PrefSellerIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrefSellerIDComboBox.SelectedIndexChanged

        If Me.PrefSellerIDComboBox.SelectedIndex = Sellercount Then
            Me.PrefSellerIDComboBox.SelectedIndex = -1
            Me.PrefSellerIDComboBox.Text = "-Select Seller-"

        ElseIf Me.PrefSellerIDComboBox.SelectedIndex = Sellercount + 1 Then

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

            Call LoadSellerList()

        End If

    End Sub

    Private Sub IncActComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IncActComboBox.SelectedIndexChanged

        If Me.IncActComboBox.SelectedIndex = IncomeActcount Then
            Me.IncActComboBox.SelectedIndex = -1
            Me.IncActComboBox.Text = "-Select Account-"

        ElseIf Me.IncActComboBox.SelectedIndex = IncomeActcount + 1 Then

            Call AddMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = 0
                ' .AccountTypeBindingSource.Filter = "AccountTypeID = 9 OR AccountTypeID = 10"
                If Me.ItemTypeComboBox.SelectedValue = 6 Then 'Payment
                    .AccountTypeID = 6 'Bank
                ElseIf Me.ItemTypeComboBox.SelectedValue = 5 Then 'Discount
                    .AccountTypeID = 11 'Expense
                Else
                    .AccountTypeID = 9 'Income
                End If

        'reset to NOT Clone, in case clone had been run before
        .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadIncomeAccountList()

        End If

    End Sub

    Private Sub SalesTaxComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesTaxComboBox.SelectedIndexChanged

        If Me.SalesTaxComboBox.SelectedIndex = SalesTaxcount Then
            Me.SalesTaxComboBox.SelectedIndex = -1
            Me.SalesTaxComboBox.Text = "-Select Tax-"

        ElseIf Me.SalesTaxComboBox.SelectedIndex = SalesTaxcount + 1 Then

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

            Call LoadSalesTaxList()

        End If

    End Sub

    Private Sub PymtMethodIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PymtMethodIDComboBox.SelectedIndexChanged

        If Me.PymtMethodIDComboBox.SelectedIndex = Pymtcount Then
            Me.PymtMethodIDComboBox.SelectedIndex = -1
            Me.PymtMethodIDComboBox.Text = "-Select Payment Method-"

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

    Private Sub AssetActComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AssetActComboBox.SelectedIndexChanged

        If Me.AssetActComboBox.SelectedIndex = AssetActcount Then
            Me.AssetActComboBox.SelectedIndex = -1
            Me.AssetActComboBox.Text = "-Select Account-"

        ElseIf Me.AssetActComboBox.SelectedIndex = AssetActcount + 1 Then

            Call AddMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = 0
                '.AccountTypeBindingSource.Filter = "AccountTypeID = 14"
                .AccountTypeID = 14
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadAssetAccountList()

        End If

    End Sub

    Private Sub BankAcIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankAcIDComboBox.SelectedIndexChanged

        If Me.BankAcIDComboBox.SelectedIndex = BankActcount Then
            Me.BankAcIDComboBox.SelectedIndex = -1
            Me.BankAcIDComboBox.Text = "-Select Account-"

        ElseIf Me.BankAcIDComboBox.SelectedIndex = BankActcount + 1 Then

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

            Call LoadBankAccountList()

        End If

    End Sub


    Private Sub DialogItemsCostTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogItemsCostTextBox.Leave
        FormatMe(DialogItemsCostTextBox)
    End Sub

    Private Sub DialogItemsCostTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsCostTextBox.TextChanged

        ValidateMe(Me.DialogItemsCostTextBox)

        If Me.DialogItemsCostTextBox.Text = "" Then
            Me.DialogItemsCostTextBox.Text = 0
        ElseIf Me.DialogItemsOnHandTextBox.Text = "" Then
            Me.DialogItemsOnHandTextBox.Text = 0
        End If

        If _itemID = 0 And isfrmLoaded = True Then
            Me.DialogItemsTotalValueTextBox.Text = CDec(Me.DialogItemsCostTextBox.Text) * CDec(Me.DialogItemsOnHandTextBox.Text)
        End If
        FormatMe(DialogItemsTotalValueTextBox)

    End Sub

    Private Sub DialogItemsSalePriceTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogItemsSalePriceTextBox.Leave
        FormatMe(DialogItemsSalePriceTextBox)
    End Sub

    Private Sub DialogItemsSalePriceTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsSalePriceTextBox.TextChanged
        ValidateMe(DialogItemsSalePriceTextBox)
    End Sub

    Private Sub DialogItemsTotalValueTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogItemsTotalValueTextBox.Leave
        FormatMe(DialogItemsTotalValueTextBox)
    End Sub

    Private Sub DialogItemsTotalValueTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsTotalValueTextBox.TextChanged
        'ValidateMe(DialogItemsTotalValueTextBox)

        If Not IsNumeric(Me.DialogItemsTotalValueTextBox.Text) Then
            'System.Console.Beep()
            Me.DialogItemsTotalValueTextBox.Text = 0
        End If

    End Sub


    Private Sub DialogItemsOnHandTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogItemsOnHandTextBox.Leave
        FormatMe(Me.DialogItemsOnHandTextBox)
    End Sub

    Private Sub DialogItemsOnHandTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsOnHandTextBox.TextChanged

        ValidateMe(Me.DialogItemsOnHandTextBox)

        If Me.DialogItemsCostTextBox.Text = "" Then
            Me.DialogItemsCostTextBox.Text = 0
        ElseIf Me.DialogItemsOnHandTextBox.Text = "" Then
            Me.DialogItemsOnHandTextBox.Text = 0
        End If

        If _itemID = 0 And isfrmLoaded = True Then
            Me.DialogItemsTotalValueTextBox.Text = CDec(Me.DialogItemsCostTextBox.Text) * CDec(Me.DialogItemsOnHandTextBox.Text)
        End If
        FormatMe(DialogItemsTotalValueTextBox)

    End Sub


    Private Sub DialogItemsOnOrderTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogItemsOnOrderTextBox.Leave
        FormatMe(Me.DialogItemsOnOrderTextBox)
    End Sub

    Private Sub DialogItemsOnOrderTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsOnOrderTextBox.TextChanged

        If Not IsNumeric(Me.DialogItemsOnOrderTextBox.Text) Then
            System.Console.Beep()
            Me.DialogItemsOnOrderTextBox.Text = 0
        End If

    End Sub


    Private Sub DialogItemsMinTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogItemsMinTextBox.Leave
        FormatMe(Me.DialogItemsMinTextBox)
    End Sub

    Private Sub DialogItemsMinTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsMinTextBox.TextChanged

        If Not IsNumeric(Me.DialogItemsMinTextBox.Text) Then
            System.Console.Beep()
            Me.DialogItemsMinTextBox.Text = 0
        End If

    End Sub


    Private Sub DialogItemsMaxTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogItemsMaxTextBox.Leave
        FormatMe(Me.DialogItemsMaxTextBox)
    End Sub

    Private Sub DialogItemsMaxTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsMaxTextBox.TextChanged

        If Not IsNumeric(Me.DialogItemsMaxTextBox.Text) Then
            System.Console.Beep()
            Me.DialogItemsMaxTextBox.Text = 0
        End If

    End Sub

#End Region

    Private Sub CoAssetComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CoAssetComboBox.SelectedIndexChanged

        If Me.CoAssetComboBox.SelectedIndex = AssetActcount Then
            Me.CoAssetComboBox.SelectedIndex = -1
            Me.CoAssetComboBox.Text = "-Select Account-"

        ElseIf Me.CoAssetComboBox.SelectedIndex = AssetActcount + 1 Then

            Call AddMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = 0
                '.AccountTypeBindingSource.Filter = "AccountTypeID = 1"
                .AccountTypeID = 1
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadCoAssetAccountList()

        End If

    End Sub

    Private Sub CoAssetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CoAssetButton.Click

        If Me.CoAssetComboBox.SelectedIndex > -1 And Me.CoAssetComboBox.SelectedIndex < AssetActcount Then

            Dim MyID As Integer = GetCurrentCoAssetAccountID()
            Me.AssetAcID = MyID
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

            Call LoadCoAssetAccountList()

        End If
    End Sub

    Private Sub ItemsDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
        '  Me.ItemTypeComboBox.SelectedValue = 1

    End Sub

    Private Sub OtherListsDialogItemsDisplayPanel_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles OtherListsDialogItemsDisplayPanel.Paint

    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub LetterIDLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub AssetDetailsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AssetDetailsButton.Click

        If FrmShown Then

            If _itemID > 0 Then
                Dim frm As New AssetDetails
                frm.ItemID = _itemID
                frm.ShowDialog()

            End If
        End If
    End Sub
End Class