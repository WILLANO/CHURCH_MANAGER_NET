Imports System.Data.OleDb

Public Class TypedDataset

    Private _salesNewID As Integer = 0
    Private _ProductNewID As Integer = 0

    Public Property SalesNewID() As Integer
        Get
            Return _salesNewID
        End Get
        Set(ByVal value As Integer)
            _salesNewID = value
        End Set
    End Property

    Public Property ProductNewID() As Integer
        Get
            Return _ProductNewID
        End Get
        Set(ByVal value As Integer)
            _ProductNewID = value
        End Set
    End Property

#Region "Private Properties"

#Region "Journal Properties"

    'Common Properties
    Private _accountnewID As Integer = 0
    Private _customernewID As Integer = 0
    Private _suppliernewID As Integer = 0

    Private _newID As Integer = 0
    Private _bsnewID As Integer = 0
    Private _plnewID As Integer = 0
    Private _journalnewID As Integer = 0
    Private _dated As Date = Date.Now()
    Private _lastUpdated As Date = Date.Now()
    Private _staffID As Integer = 0

    Private _journalNo As String = ""
    Private _transTypeID As Integer
    Private _closedFY As Boolean = False
    Private _posted As Boolean = True
    Private _nameID As Integer
    Private _tableID As Integer
    Private _tableName As String = ""

    Private _description As String = ""
    Private _accountID As Integer = 0
    Private _amount As Double = 0.0
    Private _drCrID As Integer

    'Journal Properties
    Private _journalID As Integer
    Private _dateDue As Date = Date.Now()
    Private _pymtMethodID As Integer
    Private _supplierID As Integer
    Private _customerID As Integer
    Private _address As String = ""
    Private _classID As Integer
    Private _memo As String = ""
    Private _custMsg As String = ""
    Private _amtDue As Double = 0.0
    Private _amtPaid As Double = 0.0
    Private _opening As Boolean = False
    Private _FYClosed As Boolean = False
    Private _exchangeRate As Double = 1.0

    Private _activityID As Integer = 1


    Private _paid As Boolean
    Private _void As Boolean
    Private _billRecd As Boolean
    Private _billed As Boolean = False
    Private _credit As Boolean
    Private _tobePrinted As Boolean
    Private _inclVAT As Boolean
    Private _delivered As Boolean
    Private _undeposited As Boolean
    Private _bankActID As Integer
    Private _poNo As String = ""
    Private _chequeNo As String = ""

    'BS/PL Properties
    Private _quan As Double = 0.0
    Private _itemID As Integer
    Private _rate As Double = 0.0
    Private _taxID As Integer
    Private _taxAmt As Double = 0.0
    Private _journalPLID As Integer
    Private _journalBSID As Integer

    Private _actPostID As Integer

    'Recive/Bill Payment
    Private _pymtJournalID As Integer
    Private _pymtAppliedTo As Boolean
    Private _pymtAmtDue As Double = 0.0
    Private _pymtCredits As Double = 0.0
    Private _pymtPaid As Boolean

    Private _actDepositedTo As Integer
    Private _depositedTo As Boolean = True
    Private _undepositedGrp As Boolean = False

#End Region

#Region "Item Properties"

    Private _itemNewID As Integer = 0
    Private _itemLastUpdated As Date = Now()

    Private _itemItemID As Integer = 0

    Private _itemItemTypeID As Integer
    Private _itemItemName As String = ""
    Private _itemItemCode As String = ""
    Private _itemSubItem As Boolean = False
    Private _itemParentItemID As Integer
    Private _itemSubContracted As Boolean = False
    Private _itemPurchaseDesc As String = ""
    Private _itemCost As Double
    Private _itemCOGSAcID As Integer
    Private _itemPurchaseTaxID As Integer
    Private _itemPrefSellerID As Integer
    Private _itemSalesDesc As String = ""
    Private _itemSalePrice As Double
    Private _itemIncAcID As Integer
    Private _itemSaleTaxID As Integer
    Private _itemPymtMethodID As Integer
    Private _itemAssetAcID As Integer
    Private _itemTotalValue As Double
    Private _itemValuationID As Integer
    Private _itemOnHand As Double
    Private _itemOnOrder As Double
    Private _itemMin As Double
    Private _itemMax As Double
    Private _itemBankAcID As Integer
    Private _itemDepositedTo As Boolean = False
    Private _itemInclVAT As Boolean = False
    Private _itemInActive As Boolean = False
    Private _itemItemDetails As String = ""
    Private _itemGroupItem As Boolean = False

    'Item Group
    Private _itemGPItemGrpID As Integer
    Private _itemGPItemInGrpID As Integer
    Private _itemGPTaxID As Integer
    Private _itemGPQuantity As Double

#End Region

#End Region

#Region "Property Values"

#Region "Journal Property Values"

    'Common Property Values
    Public Property AccountNewID() As Integer
        Get
            Return _accountnewID
        End Get
        Set(ByVal value As Integer)
            _accountnewID = value
        End Set
    End Property

    Public Property CustomerNewID() As Integer
        Get
            Return _customernewID
        End Get
        Set(ByVal value As Integer)
            _customernewID = value
        End Set
    End Property

    Public Property SupplierNewID() As Integer
        Get
            Return _suppliernewID
        End Get
        Set(ByVal value As Integer)
            _suppliernewID = value
        End Set
    End Property

    Public Property NewID() As Integer
        Get
            Return _newID
        End Get
        Set(ByVal value As Integer)
            _newID = value
        End Set
    End Property

    Public Property JournalNewID() As Integer
        Get
            Return _journalnewID
        End Get
        Set(ByVal value As Integer)
            _journalnewID = value
        End Set
    End Property

    Public Property BSNewID() As Integer
        Get
            Return _bsnewID
        End Get
        Set(ByVal value As Integer)
            _bsnewID = value
        End Set
    End Property

    Public Property PLNewID() As Integer
        Get
            Return _plnewID
        End Get
        Set(ByVal value As Integer)
            _plnewID = value
        End Set
    End Property

    Public Property StaffID() As Integer
        Get
            Return _staffID
        End Get
        Set(ByVal value As Integer)
            _staffID = value
        End Set
    End Property

    Public Property ActivityID() As Integer
        Get
            Return _activityID
        End Get
        Set(ByVal value As Integer)
            _activityID = value
        End Set
    End Property


    Public Property Dated() As Date
        Get
            Return _dated
        End Get
        Set(ByVal value As Date)
            _dated = value
        End Set
    End Property

    Public Property LastUpdated() As Date
        Get
            Return _lastUpdated
        End Get
        Set(ByVal value As Date)
            _lastUpdated = value
        End Set
    End Property

    Public Property JournalNo() As String
        Get
            Return _journalNo
        End Get
        Set(ByVal value As String)
            _journalNo = value
        End Set
    End Property

    Public Property TransTypeID() As Integer
        Get
            Return _transTypeID
        End Get
        Set(ByVal value As Integer)
            _transTypeID = value
        End Set
    End Property

    Public Property ClosedFY() As Boolean
        Get
            Return _closedFY
        End Get
        Set(ByVal value As Boolean)
            _closedFY = value
        End Set
    End Property

    Public Property Posted() As Boolean
        Get
            Return _posted
        End Get
        Set(ByVal value As Boolean)
            _posted = value
        End Set
    End Property

    Public Property NameID() As Integer
        Get
            Return _nameID
        End Get
        Set(ByVal value As Integer)
            _nameID = value
        End Set
    End Property

    Public Property TableID() As Integer
        Get
            Return _tableID
        End Get
        Set(ByVal value As Integer)
            _tableID = value
        End Set
    End Property

    Public Property TableName() As String
        Get
            Return _tableName
        End Get
        Set(ByVal value As String)
            _tableName = value
        End Set
    End Property

    Public Property Description() As String
        Get
            Return _description
        End Get
        Set(ByVal value As String)
            _description = value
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

    Public Property Amount() As Double
        Get
            Return _amount
        End Get
        Set(ByVal value As Double)
            _amount = value
        End Set
    End Property

    Public Property DrCrID() As Integer
        Get
            Return _drCrID
        End Get
        Set(ByVal value As Integer)
            _drCrID = value
        End Set
    End Property


    Public Property FYClosed() As Boolean
        Get
            Return _FYClosed
        End Get
        Set(ByVal value As Boolean)
            _FYClosed = value
        End Set
    End Property


    'Journal Property Values
    Public Property JournalID() As Integer
        Get
            Return _journalID
        End Get
        Set(ByVal value As Integer)
            _journalID = value
        End Set
    End Property

    Public Property DateDue() As Date
        Get
            Return _dateDue
        End Get
        Set(ByVal value As Date)
            _dateDue = value
        End Set
    End Property

    Public Property PymtMethodID() As Integer
        Get
            Return _pymtMethodID
        End Get
        Set(ByVal value As Integer)
            _pymtMethodID = value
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

    Public Property CustomerID() As Integer
        Get
            Return _customerID
        End Get
        Set(ByVal value As Integer)
            _customerID = value
        End Set
    End Property

    Public Property Address() As String
        Get
            Return _address
        End Get
        Set(ByVal value As String)
            _address = value
        End Set
    End Property

    Public Property ClassID() As Integer
        Get
            Return _classID
        End Get
        Set(ByVal value As Integer)
            _classID = value
        End Set
    End Property

    Public Property Memo() As String
        Get
            Return _memo
        End Get
        Set(ByVal value As String)
            _memo = value
        End Set
    End Property

    Public Property CustMsg() As String
        Get
            Return _custMsg
        End Get
        Set(ByVal value As String)
            _custMsg = value
        End Set
    End Property

    Public Property AmtDue() As Double
        Get
            Return _amtDue
        End Get
        Set(ByVal value As Double)
            _amtDue = value
        End Set
    End Property

    Public Property AmtPaid() As Double
        Get
            Return _amtPaid
        End Get
        Set(ByVal value As Double)
            _amtPaid = value
        End Set
    End Property


    Public Property Opening() As Boolean
        Get
            Return _opening
        End Get
        Set(ByVal value As Boolean)
            _opening = value
        End Set
    End Property

    Public Property Paid() As Boolean
        Get
            Return _paid
        End Get
        Set(ByVal value As Boolean)
            _paid = value
        End Set
    End Property

    Public Property Void() As Boolean
        Get
            Return _void
        End Get
        Set(ByVal value As Boolean)
            _void = value
        End Set
    End Property

    Public Property BillRecd() As Boolean
        Get
            Return _billRecd
        End Get
        Set(ByVal value As Boolean)
            _billRecd = value
        End Set
    End Property

    Public Property Billed() As Boolean
        Get
            Return _billed
        End Get
        Set(ByVal value As Boolean)
            _billed = value
        End Set
    End Property

    Public Property Credit() As Boolean
        Get
            Return _credit
        End Get
        Set(ByVal value As Boolean)
            _credit = value
        End Set
    End Property

    Public Property ToBePrinted() As Boolean
        Get
            Return _tobePrinted
        End Get
        Set(ByVal value As Boolean)
            _tobePrinted = value
        End Set
    End Property

    Public Property InclVAT() As Boolean
        Get
            Return _inclVAT
        End Get
        Set(ByVal value As Boolean)
            _inclVAT = value
        End Set
    End Property

    Public Property Delivered() As Boolean
        Get
            Return _delivered
        End Get
        Set(ByVal value As Boolean)
            _delivered = value
        End Set
    End Property

    Public Property Undeposited() As Boolean
        Get
            Return _undeposited
        End Get
        Set(ByVal value As Boolean)
            _undeposited = value
        End Set
    End Property

    Public Property BankActID() As Integer
        Get
            Return _bankActID
        End Get
        Set(ByVal value As Integer)
            _bankActID = value
        End Set
    End Property

    Public Property PONo() As String
        Get
            Return _poNo
        End Get
        Set(ByVal value As String)
            _poNo = value
        End Set
    End Property

    Public Property ChequeNo() As String
        Get
            Return _chequeNo
        End Get
        Set(ByVal value As String)
            _chequeNo = value
        End Set
    End Property

    Public Property ExchangeRate() As Double
        Get
            Return _exchangeRate
        End Get
        Set(ByVal value As Double)
            _exchangeRate = value
        End Set
    End Property


    'BS/PL Property Values
    Public Property Quan() As Double
        Get
            Return _quan
        End Get
        Set(ByVal value As Double)
            _quan = value
        End Set
    End Property

    Public Property Rate() As Double
        Get
            Return _rate
        End Get
        Set(ByVal value As Double)
            _rate = value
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

    Public Property TaxID() As Integer
        Get
            Return _taxID
        End Get
        Set(ByVal value As Integer)
            _taxID = value
        End Set
    End Property

    Public Property TaxAmt() As Double
        Get
            Return _taxAmt
        End Get
        Set(ByVal value As Double)
            _taxAmt = value
        End Set
    End Property

    Public Property JournalPLID() As Integer
        Get
            Return _journalPLID
        End Get
        Set(ByVal value As Integer)
            _journalPLID = value
        End Set
    End Property

    Public Property JournalBSID() As Integer
        Get
            Return _journalBSID
        End Get
        Set(ByVal value As Integer)
            _journalBSID = value
        End Set
    End Property

    Public Property ActPostID() As Integer
        Get
            Return _actPostID
        End Get
        Set(ByVal value As Integer)
            _actPostID = value
        End Set
    End Property


    'Payment Property Values
    Public Property PymtJournalID() As Integer
        Get
            Return _pymtJournalID
        End Get
        Set(ByVal value As Integer)
            _pymtJournalID = value
        End Set
    End Property

    Public Property PymtAppliedTo() As Boolean
        Get
            Return _pymtAppliedTo
        End Get
        Set(ByVal value As Boolean)
            _pymtAppliedTo = value
        End Set
    End Property

    Public Property PymtAmtDue() As Double
        Get
            Return _pymtAmtDue
        End Get
        Set(ByVal value As Double)
            _pymtAmtDue = value
        End Set
    End Property

    Public Property PymtCredits() As Double
        Get
            Return _pymtAmtDue
        End Get
        Set(ByVal value As Double)
            _pymtAmtDue = value
        End Set
    End Property

    Public Property PymtPaid() As Boolean
        Get
            Return _pymtPaid
        End Get
        Set(ByVal value As Boolean)
            _pymtPaid = value
        End Set
    End Property


    Public Property DepositedTo() As Boolean
        Get
            Return _depositedTo
        End Get
        Set(ByVal value As Boolean)
            _depositedTo = value
        End Set
    End Property

    Public Property UndepositedGrp() As Boolean
        Get
            Return _undepositedGrp
        End Get
        Set(ByVal value As Boolean)
            _undepositedGrp = value
        End Set
    End Property

    Public Property ActDepositedTo() As Integer
        Get
            Return _actDepositedTo
        End Get
        Set(ByVal value As Integer)
            _actDepositedTo = value
        End Set
    End Property

#End Region

#Region "Item Property Values"

    Private _itemStockInHandID As Integer
    Private _itemStockInTransID As Integer
    Private _myJournalRtnID As Integer

    Public Property ItemStockInHandID() As Integer

        Get
            Return _itemStockInHandID

        End Get
        Set(ByVal value As Integer)

            _itemStockInHandID = value

        End Set

    End Property

    Public Property ItemStockInTransID() As Integer

        Get
            Return _itemStockInTransID

        End Get
        Set(ByVal value As Integer)

            _itemStockInTransID = value

        End Set

    End Property

    Public Property MyJournalRtnID() As Integer

        Get
            Return _myJournalRtnID

        End Get
        Set(ByVal value As Integer)

            _myJournalRtnID = value

        End Set

    End Property


    Public Property ItemNewID() As Integer

        Get
            Return _itemNewID
        End Get
        Set(ByVal value As Integer)
            _itemNewID = value
        End Set

    End Property

    Public Property ItemLastUpdated() As Date

        Get
            Return _itemLastUpdated
        End Get
        Set(ByVal value As Date)
            _itemLastUpdated = value
        End Set

    End Property

    Public Property ItemItemID() As Integer

        Get
            Return _itemItemID
        End Get
        Set(ByVal value As Integer)
            _itemItemID = value
        End Set

    End Property

    Public Property ItemItemTypeID() As Integer

        Get
            Return _itemItemTypeID

        End Get
        Set(ByVal value As Integer)

            _itemItemTypeID = value

        End Set

    End Property

    Public Property ItemItemName() As String

        Get
            Return _itemItemName
        End Get
        Set(ByVal value As String)
            _itemItemName = value
        End Set

    End Property

    Public Property ItemItemCode() As String

        Get
            Return _itemItemCode
        End Get
        Set(ByVal value As String)
            _itemItemCode = value
        End Set

    End Property

    Public Property ItemSubItem() As Double

        Get
            Return _itemSubItem
        End Get
        Set(ByVal value As Double)
            _itemSubItem = value
        End Set

    End Property

    Public Property ItemParentItemID() As Integer

        Get
            Return _itemParentItemID
        End Get
        Set(ByVal value As Integer)
            _itemParentItemID = value
        End Set

    End Property

    Public Property ItemSubContracted() As Double

        Get
            Return _itemSubContracted
        End Get
        Set(ByVal value As Double)
            _itemSubContracted = value
        End Set

    End Property

    Public Property ItemPurchaseDesc() As String

        Get
            Return _itemPurchaseDesc
        End Get
        Set(ByVal value As String)
            _itemPurchaseDesc = value
        End Set

    End Property

    Public Property ItemCost() As Double

        Get
            Return _itemCost
        End Get
        Set(ByVal value As Double)
            _itemCost = value
        End Set

    End Property

    Public Property ItemCOGSAcID() As Integer

        Get
            Return _itemCOGSAcID
        End Get
        Set(ByVal value As Integer)
            _itemCOGSAcID = value
        End Set

    End Property

    Public Property ItemPurchaseTaxID() As Integer

        Get
            Return _itemPurchaseTaxID
        End Get
        Set(ByVal value As Integer)
            _itemPurchaseTaxID = value
        End Set

    End Property

    Public Property ItemPrefSellerID() As Integer

        Get
            Return _itemPrefSellerID
        End Get
        Set(ByVal value As Integer)
            _itemPrefSellerID = value
        End Set

    End Property

    Public Property ItemSalesDesc() As String

        Get
            Return _itemSalesDesc
        End Get
        Set(ByVal value As String)
            _itemSalesDesc = value
        End Set

    End Property

    Public Property ItemSalePrice() As Double

        Get
            Return _itemSalePrice
        End Get
        Set(ByVal value As Double)
            _itemSalePrice = value
        End Set

    End Property

    Public Property ItemIncAcID() As Integer

        Get
            Return _itemIncAcID
        End Get
        Set(ByVal value As Integer)
            _itemIncAcID = value
        End Set

    End Property

    Public Property ItemSaleTaxID() As Integer

        Get
            Return _itemSaleTaxID
        End Get
        Set(ByVal value As Integer)
            _itemSaleTaxID = value
        End Set

    End Property

    Public Property ItemPymtMethodID() As Integer

        Get
            Return _itemPymtMethodID
        End Get
        Set(ByVal value As Integer)
            _itemPymtMethodID = value
        End Set

    End Property

    Public Property ItemAssetAcID() As Integer

        Get
            Return _itemAssetAcID
        End Get
        Set(ByVal value As Integer)
            _itemAssetAcID = value
        End Set

    End Property

    Public Property ItemTotalValue() As Double

        Get
            Return _itemTotalValue
        End Get
        Set(ByVal value As Double)
            _itemTotalValue = value
        End Set

    End Property

    Public Property ItemValuationID() As Integer

        Get
            Return _itemValuationID
        End Get
        Set(ByVal value As Integer)
            _itemValuationID = value
        End Set

    End Property

    Public Property ItemOnHand() As Double

        Get
            Return _itemOnHand
        End Get
        Set(ByVal value As Double)
            _itemOnHand = value
        End Set

    End Property

    Public Property ItemOnOrder() As Double

        Get
            Return _itemOnOrder
        End Get
        Set(ByVal value As Double)
            _itemOnOrder = value
        End Set

    End Property

    Public Property ItemMin() As Double

        Get
            Return _itemMin
        End Get
        Set(ByVal value As Double)
            _itemMin = value
        End Set

    End Property

    Public Property ItemMax() As Double

        Get
            Return _itemMax
        End Get
        Set(ByVal value As Double)
            _itemMax = value
        End Set

    End Property

    Public Property ItemBankAcID() As Integer

        Get
            Return _itemBankAcID
        End Get
        Set(ByVal value As Integer)
            _itemBankAcID = value
        End Set

    End Property

    Public Property ItemDepositedTo() As Double

        Get
            Return _itemDepositedTo
        End Get
        Set(ByVal value As Double)
            _itemDepositedTo = value
        End Set

    End Property

    Public Property ItemInclVAT() As Double

        Get
            Return _itemInclVAT
        End Get
        Set(ByVal value As Double)
            _itemInclVAT = value
        End Set

    End Property

    Public Property ItemInActive() As Double

        Get
            Return _itemInActive
        End Get
        Set(ByVal value As Double)
            _itemInActive = value
        End Set

    End Property

    Public Property ItemItemDetails() As String

        Get
            Return _itemItemDetails
        End Get
        Set(ByVal value As String)
            _itemItemDetails = value
        End Set

    End Property

    Public Property ItemGroupItem() As Boolean

        Get
            Return _itemGroupItem
        End Get
        Set(ByVal value As Boolean)
            _itemGroupItem = value
        End Set

    End Property


    'Item Group
    Public Property ItemGPItemGrpID() As Integer

        Get
            Return _itemGPItemGrpID
        End Get
        Set(ByVal value As Integer)
            _itemGPItemGrpID = value
        End Set

    End Property

    Public Property ItemGPItemInGrpID() As Integer

        Get
            Return _itemGPItemInGrpID
        End Get
        Set(ByVal value As Integer)
            _itemGPItemInGrpID = value
        End Set

    End Property

    Public Property ItemGPTaxID() As Integer

        Get
            Return _itemGPTaxID
        End Get
        Set(ByVal value As Integer)
            _itemGPTaxID = value
        End Set

    End Property

    Public Property ItemGPQuantity() As Double

        Get
            Return _itemGPQuantity
        End Get
        Set(ByVal value As Double)
            _itemGPQuantity = value
        End Set

    End Property

#End Region

#End Region

#Region "ActPosting"

    Public Sub NewPosting()


        'set the parameters
        With cmdPostNew

            .Parameters("JournalID").Value = _journalID
            .Parameters("Description").Value = _description
            .Parameters("JournalBSID").Value = _journalBSID
            .Parameters("JournalPLID").Value = _journalPLID
            .Parameters("JournalNo").Value = _journalNo
            .Parameters("Dated").Value = _dated
            .Parameters("TransTypeID").Value = _transTypeID
            .Parameters("AccountID").Value = _accountID
            .Parameters("DrCrID").Value = _drCrID
            .Parameters("Amount").Value = _amount
            .Parameters("Posted").Value = _posted
            .Parameters("ClosedFY").Value = _closedFY
            .Parameters("NameID").Value = _nameID
            .Parameters("TableID").Value = _tableID
            .Parameters("TableName").Value = _tableName
            .Parameters("StaffID").Value = _staffID
            .Parameters("ExchangeRate").Value = ExRate
            .Parameters("CurrencyID").Value = FCurrencyID
            .Parameters("Active").Value = 1
            .Parameters("ClassID").Value = _classID

            .Parameters("ActivityID").Value = 1

            .Parameters("CompanyID").Value = MyCompanyID
            .Parameters("LastUpdated").Value = Date.Now()

            'insert the record and pick the number of rows affected
            Dim rowsAffected As Integer
            'open the connection

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            .Connection = con

            rowsAffected = .ExecuteNonQuery
            con.Close()

            'If rowsAffected > 0 Then
            '    'MessageBox.Show("Posting successful", "Posting")
            '    Call AddSuccessMessage()
            'Else
            '    'MessageBox.Show("Posting failed", "Posting")
            '    Call ProblemMessage()
            'End If


        End With


    End Sub

    Public Sub EditPosting()

        'set the parameters
        With cmdPostUpdate

            .Parameters("JournalID").Value = _journalID
            .Parameters("Description").Value = _description
            .Parameters("JournalBSID").Value = _journalBSID
            .Parameters("JournalPLID").Value = _journalPLID
            .Parameters("JournalNo").Value = _journalNo
            .Parameters("Dated").Value = _dated
            .Parameters("TransTypeID").Value = _transTypeID
            .Parameters("AccountID").Value = _accountID
            .Parameters("DrCrID").Value = _drCrID
            .Parameters("Amount").Value = _amount
            .Parameters("Posted").Value = _posted
            .Parameters("ClosedFY").Value = _closedFY
            .Parameters("NameID").Value = _nameID
            .Parameters("TableID").Value = _tableID
            .Parameters("TableName").Value = _tableName
            .Parameters("StaffID").Value = _staffID
            .Parameters("LastUpdated").Value = _lastUpdated

            .Parameters("Original_ActPostID").Value = _actPostID


            'insert the record and pick the number of rows affected
            'open the connection

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            .Connection = con

            Dim rowsAffected As Integer
            rowsAffected = .ExecuteNonQuery
            con.Close()

            If rowsAffected > 0 Then
                'MessageBox.Show("Posting successful", "Posting")
                Call AddSuccessMessage()
            Else
                'MessageBox.Show("Posting failed", "Posting")
                Call ProblemMessage()
            End If



        End With

    End Sub

#End Region

#Region "JounalDetailEdit"

    Public Sub JournalPLAdd()

        'set the parameters
        With cmdJournalPLInsert

            .Parameters("JournalID").Value = _journalID
            .Parameters("Description").Value = _description
            .Parameters("Amount").Value = _amount
            .Parameters("TaxID").Value = _taxID
            .Parameters("TaxAmt").Value = _taxAmt
            .Parameters("AccountID").Value = _accountID
            .Parameters("DrCrID").Value = _drCrID
            .Parameters("LastUpdated").Value = _lastUpdated

            'insert the record and pick the number of rows affected
            Dim rowsAffected As Integer
            'open the connection

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            .Connection = con

            rowsAffected = .ExecuteNonQuery

            'execute the execute SQL to pick the ID of the newly inserted row
            'NB: this query must be executed before closing the current connection
            Dim dr As OleDbDataReader
            dr = cmdGetJournalPLSavedID.ExecuteReader

            'return the newID for use in other codes
            dr.Read()

            'pass on the new ID to the form
            PLNewID = dr("NewID")

            con.Close()

            If rowsAffected > 0 Then
                'MessageBox.Show("Posting successful", "Posting")
                Call AddSuccessMessage()
            Else
                'MessageBox.Show("Posting failed", "Posting")
                Call ProblemMessage()
            End If

        End With

    End Sub

    Public Sub JournalPLUpdate()

        'set parameters
        With cmdJournalPLUpdate

            .Parameters("JournalID").Value = _journalID
            .Parameters("Description").Value = _description
            .Parameters("Amount").Value = _amount
            .Parameters("TaxID").Value = _taxID
            .Parameters("TaxAmt").Value = _taxAmt
            .Parameters("AccountID").Value = _accountID
            .Parameters("DrCrID").Value = _drCrID
            .Parameters("LastUpdated").Value = _lastUpdated

            .Parameters("Original_JournalPLID").Value = _journalPLID


            'insert the record and pick the number of rows affected
            Dim rowsAffected As Integer
            'open the connection

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If
            .Connection = con

            rowsAffected = .ExecuteNonQuery
            con.Close()

            If rowsAffected > 0 Then
                'MessageBox.Show("Posting successful", "Posting")
                Call AddSuccessMessage()
            Else
                'MessageBox.Show("Posting failed", "Posting")
                Call ProblemMessage()
            End If


        End With


    End Sub

    Public Sub JournalBSAdd()

        'set the parameters
        With cmdJournalBSInsert

            .Parameters("JournalID").Value = _journalID
            .Parameters("ItemID").Value = _itemID
            .Parameters("Description").Value = _description
            .Parameters("Quan").Value = _quan
            .Parameters("Rate").Value = _rate
            .Parameters("Amount").Value = _amount
            .Parameters("TaxID").Value = _taxID
            .Parameters("TaxAmt").Value = _taxAmt
            .Parameters("AccountID").Value = _accountID
            .Parameters("DrCrID").Value = _drCrID
            .Parameters("TransTypeID").Value = _transTypeID
            .Parameters("LastUpdated").Value = _lastUpdated


            'insert the record and pick the number of rows affected
            Dim rowsAffected As Integer
            'open the connection

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If
            .Connection = con

            rowsAffected = .ExecuteNonQuery

            'execute the execute SQL to pick the ID of the newly inserted row
            'NB: this query must be executed before closing the current connection

            Dim dr As OleDbDataReader
            dr = cmdGetJournalBSSavedID.ExecuteReader

            'return the newID for use in other codes
            dr.Read()

            'pass on the new ID to the form
            BSNewID = dr("NewID")

            dr.Close()
            con.Close()

            If rowsAffected > 0 Then
                Call AddSuccessMessage()
            Else
                Call ProblemMessage()
            End If


        End With


    End Sub

    Public Sub JournalBSUpdate()

        'set the parameters
        With cmdJournalBSUpdate

            .Parameters("JournalID").Value = _journalID
            .Parameters("ItemID").Value = _itemID
            .Parameters("Description").Value = _description
            .Parameters("Quan").Value = _quan
            .Parameters("Rate").Value = _rate
            .Parameters("Amount").Value = _amount
            .Parameters("TaxID").Value = _taxID
            .Parameters("TaxAmt").Value = _taxAmt
            .Parameters("AccountID").Value = _accountID
            .Parameters("DrCrID").Value = _drCrID
            .Parameters("TransTypeID").Value = _transTypeID
            .Parameters("LastUpdated").Value = _lastUpdated

            .Parameters("@Original_JournalBSID").Value = _journalBSID


            'insert the record and pick the number of rows affected
            Dim rowsAffected As Integer
            'open the connection

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            .Connection = con
            rowsAffected = .ExecuteNonQuery
            con.Close()

            If rowsAffected > 0 Then
                'MessageBox.Show("Posting successful", "Posting")
                Call AddSuccessMessage()
            Else
                'MessageBox.Show("Posting failed", "Posting")
                Call ProblemMessage()
            End If
        End With

    End Sub

#End Region

#Region "JournalEdit"

    Public Sub JournalCreate()

        'set the parameters
        With cmdJournalInsert

            .Parameters("Dated").Value = _dated
            .Parameters("DateDue").Value = _dateDue
            .Parameters("JournalNo").Value = _journalNo
            .Parameters("PONo").Value = _poNo
            .Parameters("ChequeNo").Value = _chequeNo
            .Parameters("TransTypeID").Value = _transTypeID
            .Parameters("AccountID").Value = _accountID
            .Parameters("DrCrID").Value = _drCrID
            .Parameters("TotalAmt").Value = _amount
            .Parameters("AmountPaid").Value = _amtPaid
            .Parameters("AmtDue").Value = _amtDue

            .Parameters("ProviderID").Value = _supplierID
            .Parameters("CustomerID").Value = _customerID

            .Parameters("NameID").Value = _nameID
            .Parameters("TableID").Value = _tableID
            .Parameters("TableName").Value = _tableName
            .Parameters("ClassID").Value = _classID
            .Parameters("PymtMethodID").Value = _pymtMethodID
            .Parameters("Address").Value = _address
            .Parameters("Memo").Value = _memo
            .Parameters("CustMsg").Value = _custMsg
            .Parameters("BillRecd").Value = _billRecd
            .Parameters("Billed").Value = _billed
            .Parameters("Credit").Value = _credit
            .Parameters("InclVAT").Value = _inclVAT
            .Parameters("ToBePrinted").Value = _tobePrinted
            .Parameters("Undeposited").Value = _undeposited
            .Parameters("Delivered").Value = _delivered
            .Parameters("Paid").Value = _paid
            .Parameters("Void").Value = _void

            .Parameters("DepositedTo").Value = _depositedTo
            .Parameters("ActDepositedTo").Value = _actDepositedTo
            .Parameters("UnDepositedGrp").Value = _undepositedGrp
            .Parameters("Opening").Value = _opening
            .Parameters("Posted").Value = _posted
            .Parameters("FYClosed").Value = _FYClosed
            .Parameters("Converted").Value = False
            .Parameters("ConvertedJID").Value = _myJournalRtnID
            .Parameters("Active").Value = True

            .Parameters("ExchangeRate").Value = ExRate

            .Parameters("StaffID").Value = LoginStaffID
            .Parameters("CompanyID").Value = MyCompanyID
            .Parameters("LastUpdated").Value = _lastUpdated

            'open the connection

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            .Connection = con

            'insert the record and pick the number of rows affected
            Dim rowsAffected As Integer
            rowsAffect = 0
            rowsAffected = .ExecuteNonQuery

            'execute the execute SQL to pick the ID of the newly inserted row
            'NB: this query must be executed before closing the current connection
            'Dim Hello As String = "Get that ID"

            Dim dr As OleDbDataReader
            cmdGetJournalSavedID.Connection = con
            dr = cmdGetJournalSavedID.ExecuteReader

            'return the newID for use in other codes
            dr.Read()

            'pass on the new ID to the form
            NewID = dr("NewID")

            dr.Close()
            con.Close()

        End With

    End Sub

    Public Sub JournalEdit()

        'set the parameters
        With cmdJournalUpdate

            .Parameters("Dated").Value = _dated
            .Parameters("DateDue").Value = _dateDue
            .Parameters("JournalNo").Value = _journalNo
            .Parameters("PONo").Value = _poNo
            .Parameters("ChequeNo").Value = _chequeNo
            .Parameters("TransTypeID").Value = _transTypeID
            .Parameters("AccountID").Value = _accountID
            .Parameters("DrCrID").Value = _drCrID
            .Parameters("TotalAmt").Value = _amount
            .Parameters("AmountPaid").Value = _amtPaid
            .Parameters("AmtDue").Value = _amtDue

            .Parameters("ProviderID").Value = _supplierID
            .Parameters("CustomerID").Value = _customerID

            .Parameters("NameID").Value = _nameID
            .Parameters("TableID").Value = _tableID
            .Parameters("TableName").Value = _tableName
            .Parameters("ClassID").Value = _classID
            .Parameters("PymtMethodID").Value = _pymtMethodID
            .Parameters("Address").Value = _address
            .Parameters("Memo").Value = _memo
            .Parameters("CustMsg").Value = _custMsg
            .Parameters("BillRecd").Value = _billRecd
            .Parameters("Billed").Value = _billed
            .Parameters("Credit").Value = _credit
            .Parameters("InclVAT").Value = _inclVAT
            .Parameters("ToBePrinted").Value = _tobePrinted
            .Parameters("Undeposited").Value = _undeposited
            .Parameters("Delivered").Value = _delivered
            .Parameters("Paid").Value = _paid
            .Parameters("Void").Value = _void

            .Parameters("DepositedTo").Value = _depositedTo
            .Parameters("ActDepositedTo").Value = _actDepositedTo
            .Parameters("UnDepositedGrp").Value = _undepositedGrp
            .Parameters("Opening").Value = _opening
            .Parameters("FYClosed").Value = _FYClosed
            .Parameters("ExchangeRate").Value = ExRate
            .Parameters("LastUpdated").Value = _lastUpdated

            .Parameters("StaffID").Value = LoginStaffID
            .Parameters("CompanyID").Value = MyCompanyID
            .Parameters("Original_JournalID").Value = _journalID

        End With

        'insert the record and pick the number of rows affected
        Dim rowsAffected As Integer
        rowsAffect = 0
        'open the connection

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        With cmdJournalUpdate
            .Connection = con
            rowsAffected = .ExecuteNonQuery
        End With

        rowsAffect = rowsAffected
        con.Close()

        If rowsAffected > 0 Then
            Call AddSuccessMessage()
            rowsAffect = 2
        Else
            Call ProblemMessage()
        End If

    End Sub

    Public Sub PymtJournalEdit()

        'set the parameters
        With cmdPaymentUpdate

            .Parameters("AmtDue").Value = _pymtAmtDue
            .Parameters("Credits").Value = _pymtCredits
            .Parameters("Paid").Value = _pymtPaid

            .Parameters("LastUpdated").Value = _lastUpdated
            .Parameters("Original_JournalID").Value = _pymtJournalID

        End With

        'insert the record and pick the number of rows affected
        Dim rowsAffected As Integer
        'open the connection

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        cmdPaymentUpdate.Connection = con
        rowsAffected = cmdPaymentUpdate.ExecuteNonQuery
        con.Close()
        If rowsAffected > 0 Then
            Call AddSuccessMessage()
        Else
            Call ProblemMessage()
        End If

    End Sub

#End Region

#Region "Items"

    Public Sub ItemsCreate()

        'set the parameters
        With cmdItemsInsert
            ' MessageBox.Show("itemtypeid = " & _itemItemTypeID)

            .Parameters("ItemTypeID").Value = _itemItemTypeID
            .Parameters("ItemName").Value = _itemItemName
            .Parameters("ItemCode").Value = _itemItemCode
            .Parameters("PurchaseDesc").Value = _itemPurchaseDesc
            .Parameters("SalesDesc").Value = _itemSalesDesc
            .Parameters("SubItem").Value = _itemSubItem
            .Parameters("ParentItemID").Value = _itemParentItemID
            .Parameters("Cost").Value = _itemCost
            .Parameters("COGSAcID").Value = _itemCOGSAcID
            .Parameters("PurchaseTaxID").Value = _itemPurchaseTaxID
            .Parameters("PrefSellerID").Value = _itemPrefSellerID
            .Parameters("SalePrice").Value = _itemSalePrice
            .Parameters("IncAcID").Value = _itemIncAcID
            .Parameters("SaleTaxID").Value = _itemSaleTaxID
            .Parameters("AssetAcID").Value = _itemAssetAcID
            .Parameters("InclVAT").Value = _itemInclVAT
            .Parameters("OnHand").Value = _itemOnHand
            .Parameters("OnOrder").Value = _itemOnOrder
            .Parameters("TotalValue").Value = _itemTotalValue
            .Parameters("ValuationID").Value = _itemValuationID
            .Parameters("Min").Value = _itemMin
            .Parameters("Max").Value = _itemMax
            .Parameters("PymtMethodID").Value = _itemPymtMethodID
            .Parameters("DepositedTo").Value = _itemDepositedTo
            .Parameters("BankAcID").Value = _itemBankAcID
            .Parameters("SubContracted").Value = _itemSubContracted
            .Parameters("InActive").Value = _itemInActive
            .Parameters("ItemGroup").Value = _itemGroupItem
            .Parameters("ItemDetails").Value = _itemItemDetails

            .Parameters("StockInHandID").Value = _itemStockInHandID
            .Parameters("StockInTransID").Value = _itemStockInTransID

            .Parameters("CompanyID").Value = MyCompanyID
            .Parameters("LastUpdated").Value = _itemLastUpdated

            'open the connection

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            .Connection = con
            'insert the record and pick the number of rows affected
            Dim rowsAffected As Integer
            rowsAffected = .ExecuteNonQuery

            'execute the execute SQL to pick the ID of the newly inserted row
            'NB: this query must be executed before closing the current connection
            Dim dr As OleDbDataReader
            cmdGetItemSavedID.Connection = con
            dr = cmdGetItemSavedID.ExecuteReader

            'return the newID for use in other codes
            dr.Read()

            'pass on the new ID to the form
            ItemNewID = dr("NewID")

            dr.Close()
            con.Close()

            'MessageBox.Show("ID of the new record is : " + _newID.ToString(), "Newly inserted...")

            If rowsAffected > 0 Then
                'MessageBox.Show("successful")
                Call AddSuccessMessage()
            Else
                'MessageBox.Show("failed")
                Call ProblemMessage()
            End If

        End With

    End Sub

    Public Sub ItemsEdit()

        'set the parameters
        With cmdItemsUpdate

            .Parameters("ItemTypeID").Value = _itemItemTypeID
            .Parameters("ItemName").Value = _itemItemName
            .Parameters("ItemCode").Value = _itemItemCode
            .Parameters("PurchaseDesc").Value = _itemPurchaseDesc
            .Parameters("SalesDesc").Value = _itemSalesDesc
            .Parameters("SubItem").Value = _itemSubItem
            .Parameters("ParentItemID").Value = _itemParentItemID
            .Parameters("Cost").Value = _itemCost
            .Parameters("COGSAcID").Value = _itemCOGSAcID
            .Parameters("PurchaseTaxID").Value = _itemPurchaseTaxID
            .Parameters("PrefSellerID").Value = _itemPrefSellerID
            .Parameters("SalePrice").Value = _itemSalePrice
            .Parameters("IncAcID").Value = _itemIncAcID
            .Parameters("SaleTaxID").Value = _itemSaleTaxID
            .Parameters("AssetAcID").Value = _itemAssetAcID
            .Parameters("InclVAT").Value = _itemInclVAT
            .Parameters("OnHand").Value = _itemOnHand
            .Parameters("OnOrder").Value = _itemOnOrder
            .Parameters("TotalValue").Value = _itemTotalValue
            .Parameters("ValuationID").Value = _itemValuationID
            .Parameters("Min").Value = _itemMin
            .Parameters("Max").Value = _itemMax
            .Parameters("PymtMethodID").Value = _itemPymtMethodID
            .Parameters("DepositedTo").Value = _itemDepositedTo
            .Parameters("BankAcID").Value = _itemBankAcID
            .Parameters("SubContracted").Value = _itemSubContracted
            .Parameters("InActive").Value = _itemInActive
            .Parameters("ItemGroup").Value = _itemGroupItem
            .Parameters("ItemDetails").Value = _itemItemDetails

            .Parameters("CompanyID").Value = MyCompanyID
            .Parameters("LastUpdated").Value = _itemLastUpdated

            .Parameters("Original_ItemID").Value = _itemItemID

        End With
        'insert the record and pick the number of rows affected
        Dim rowsAffected As Integer
        rowsAffect = 0
        'open the connection

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        cmdItemsUpdate.Connection = con
        rowsAffected = cmdItemsUpdate.ExecuteNonQuery
        'rowsAffect = rowsAffected
        con.Close()

        If rowsAffected > 0 Then
            Call EditSuccessMessage()
            ' rowsAffect = 2
        Else
            Call ProblemMessage()
        End If

    End Sub

    Public Sub ItemsGroupAdd()

        'set the parameters
        With cmdItemGroupInsert

            .Parameters("GroupID").Value = _itemGPItemGrpID
            .Parameters("itemInGroupID").Value = _itemGPItemInGrpID
            .Parameters("Tax").Value = _itemGPTaxID
            .Parameters("Description").Value = _itemGPItemInGrpID
            .Parameters("Quantity").Value = _itemGPQuantity

            .Parameters("LastUpdated").Value = _itemLastUpdated


            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            .Connection = con
            'insert the record and pick the number of rows affected
            Dim rowsAffected As Integer
            rowsAffected = .ExecuteNonQuery
            con.Close()
            If rowsAffected > 0 Then
                'MessageBox.Show("successful")
                Call AddSuccessMessage()
            Else
                'MessageBox.Show("failed")
                Call ProblemMessage()
            End If

        End With

    End Sub

    Public Sub ItemsGroupEdit()

        'set the parameters
        With cmdItemGroupUpdate

            .Parameters("GroupID").Value = _itemItemID
            .Parameters("itemInGroupID").Value = _itemGPItemInGrpID
            .Parameters("Tax").Value = _itemGPTaxID
            .Parameters("Description").Value = _itemGPItemInGrpID
            .Parameters("Quantity").Value = _itemGPQuantity
            .Parameters("LastUpdated").Value = _itemLastUpdated

            .Parameters("Original_ItemGroupID").Value = _itemGPItemGrpID

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            .Connection = con
            'insert the record and pick the number of rows affected
            Dim rowsAffected As Integer
            rowsAffected = .ExecuteNonQuery
            con.Close()
            If rowsAffected > 0 Then
                'MessageBox.Show("successful")
                Call EditSuccessMessage()
            Else
                'MessageBox.Show("failed")
                Call ProblemMessage()
            End If

        End With

    End Sub

#End Region

#Region "Get New IDs"

    Public Function GetProductNewID()

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmdGetProductNewID.Connection = con
        Dim dr As OleDbDataReader
        dr = cmdGetProductNewID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        ProductNewID = dr("NewID")

        dr.Close()
        con.Close()

        Return ProductNewID

    End Function

    Public Function GetSalesNewID()

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmdGetSalesNewID.Connection = con

        Dim dr As OleDbDataReader
        dr = cmdGetSalesNewID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        SalesNewID = dr("NewID")

        dr.Close()
        con.Close()

        Return SalesNewID

    End Function

    Public Function GetItemNewID()

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If

        cmdGetItemSavedID.Connection = con
        Dim dr As OleDbDataReader
        dr = cmdGetItemSavedID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        ItemNewID = dr("NewID")

        dr.Close()
        con.Close()

        Return ItemNewID

    End Function

    Public Function GetBSNewID()

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If

        Dim dr As OleDbDataReader
        With cmdGetJournalBSSavedID
            .Connection = con
            dr = .ExecuteReader
        End With
        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        BSNewID = dr("NewID")

        dr.Close()
        con.Close()

        Return BSNewID

    End Function

    Public Function GetPLNewID()

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If

        cmdGetJournalPLSavedID.Connection = con
        Dim dr As OleDbDataReader
        dr = cmdGetJournalPLSavedID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        PLNewID = dr("NewID")

        dr.Close()
        con.Close()

        Return PLNewID

    End Function

    Public Function GetAccountNewID()

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If

        Dim dr As OleDbDataReader
        cmdGetAccountSavedID.Connection = con
        dr = cmdGetAccountSavedID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        AccountNewID = dr("NewID")

        dr.Close()
        con.Close()

        Return AccountNewID

    End Function

    Public Function GetJournalNewID()

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmdGetJournalSavedID.Connection = con
        Dim dr As OleDbDataReader
        dr = cmdGetJournalSavedID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        JournalNewID = dr("NewID")

        dr.Close()
        con.Close()

        Return JournalNewID

    End Function

    Public Function GetCustomerNewID()

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmdGetCustomerSavedID.Connection = con
        Dim dr As OleDbDataReader
        dr = cmdGetCustomerSavedID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        CustomerNewID = dr("NewID")

        dr.Close()
        con.Close()

        Return CustomerNewID

    End Function

    Public Function GetSupplierNewID()

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmdGetSupplierSavedID.Connection = con

        Dim dr As OleDbDataReader
        dr = cmdGetSupplierSavedID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        SupplierNewID = dr("NewID")

        dr.Close()
        con.Close()

        Return SupplierNewID

    End Function

    Public Function GetEmployeeNewID()

        Dim myID As Integer

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmdGetEmployeeSavedID.Connection = con

        Dim dr As OleDbDataReader
        dr = cmdGetEmployeeSavedID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        myID = dr("NewID")

        dr.Close()
        con.Close()

        Return myID

    End Function

    Public Function GetSlipNewID()

        Dim myID As Integer = 0
        If con.State = ConnectionState.Closed Then
            con.Open()
        End If
        cmdGetSlipSavedID.Connection = con
        Dim dr As OleDbDataReader
        dr = cmdGetSlipSavedID.ExecuteReader

        'return the newID for use in other codes
        dr.Read()

        'pass on the new ID to the form
        myID = dr("NewID")

        dr.Close()
        con.Close()

        Return myID

    End Function

    Public Function GetReconciliationNewID()

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        'Reset TypedDataset Connection to the Public Connection
        cmdGetReconciliationSavedID.Connection = NewCon
        Dim MyID As Integer = 0
        Try
            Dim dr As OleDbDataReader
            dr = cmdGetReconciliationSavedID.ExecuteReader
            'return the newID for use in other codes
            dr.Read()

            'pass on the new ID to the form
            MyID = dr("NewID")

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return MyID

    End Function

#End Region

End Class
