Partial Class TypedDataset
    Inherits System.ComponentModel.Component

    <System.Diagnostics.DebuggerNonUserCode()> _
    Public Sub New(ByVal Container As System.ComponentModel.IContainer)
        MyClass.New()

        'Required for Windows.Forms Class Composition Designer support
        Container.Add(Me)

    End Sub

    <System.Diagnostics.DebuggerNonUserCode()> _
    Public Sub New()
        MyBase.New()

        'This call is required by the Component Designer.
        InitializeComponent()

    End Sub

    'Component overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Component Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Component Designer
    'It can be modified using the Component Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TypedDataset))
        Me.cmdJournalUpdate = New System.Data.OleDb.OleDbCommand()
        Me.conDB = New System.Data.OleDb.OleDbConnection()
        Me.cmdJournalInsert = New System.Data.OleDb.OleDbCommand()
        Me.cmdJournalBSUpdate = New System.Data.OleDb.OleDbCommand()
        Me.cmdJournalPLInsert = New System.Data.OleDb.OleDbCommand()
        Me.cmdItemsUpdate = New System.Data.OleDb.OleDbCommand()
        Me.cmdPaymentUpdate = New System.Data.OleDb.OleDbCommand()
        Me.cmdJournalBSInsert = New System.Data.OleDb.OleDbCommand()
        Me.cmdJournalPLUpdate = New System.Data.OleDb.OleDbCommand()
        Me.cmdPostNew = New System.Data.OleDb.OleDbCommand()
        Me.cmdItemGroupInsert = New System.Data.OleDb.OleDbCommand()
        Me.cmdPostUpdate = New System.Data.OleDb.OleDbCommand()
        Me.cmdItemsInsert = New System.Data.OleDb.OleDbCommand()
        Me.cmdItemGroupUpdate = New System.Data.OleDb.OleDbCommand()
        Me.OleDbCommand1 = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetJournalSavedID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetJournalBSSavedID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetJournalPLSavedID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetItemSavedID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetAccountSavedID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetCustomerSavedID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetSupplierSavedID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetEmployeeSavedID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetSlipSavedID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetSalesNewID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetProductNewID = New System.Data.OleDb.OleDbCommand()
        Me.cmdGetReconciliationSavedID = New System.Data.OleDb.OleDbCommand()
        '
        'cmdJournalUpdate
        '
        Me.cmdJournalUpdate.CommandText = resources.GetString("cmdJournalUpdate.CommandText")
        Me.cmdJournalUpdate.Connection = Me.conDB
        Me.cmdJournalUpdate.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("PONo", System.Data.OleDb.OleDbType.WChar, 50, "PONo"), New System.Data.OleDb.OleDbParameter("ChequeNo", System.Data.OleDb.OleDbType.WChar, 50, "ChequeNo"), New System.Data.OleDb.OleDbParameter("TransTypeID", System.Data.OleDb.OleDbType.[Integer], 0, "TransTypeID"), New System.Data.OleDb.OleDbParameter("AccountID", System.Data.OleDb.OleDbType.[Integer], 0, "AccountID"), New System.Data.OleDb.OleDbParameter("DrCrID", System.Data.OleDb.OleDbType.[Integer], 0, "DrCrID"), New System.Data.OleDb.OleDbParameter("TotalAmt", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "TotalAmt", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("AmountPaid", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "AmountPaid", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("ClassID", System.Data.OleDb.OleDbType.[Integer], 0, "ClassID"), New System.Data.OleDb.OleDbParameter("PymtMethodID", System.Data.OleDb.OleDbType.[Integer], 0, "PymtMethodID"), New System.Data.OleDb.OleDbParameter("Address", System.Data.OleDb.OleDbType.WChar, 100, "Address"), New System.Data.OleDb.OleDbParameter("Memo", System.Data.OleDb.OleDbType.WChar, 255, "Memo"), New System.Data.OleDb.OleDbParameter("CustMsg", System.Data.OleDb.OleDbType.WChar, 255, "CustMsg"), New System.Data.OleDb.OleDbParameter("Billed", System.Data.OleDb.OleDbType.[Boolean], 2, "Billed"), New System.Data.OleDb.OleDbParameter("Credit", System.Data.OleDb.OleDbType.[Boolean], 2, "Credit"), New System.Data.OleDb.OleDbParameter("InclVAT", System.Data.OleDb.OleDbType.[Boolean], 2, "InclVAT"), New System.Data.OleDb.OleDbParameter("ToBePrinted", System.Data.OleDb.OleDbType.[Boolean], 2, "ToBePrinted"), New System.Data.OleDb.OleDbParameter("Undeposited", System.Data.OleDb.OleDbType.[Boolean], 2, "Undeposited"), New System.Data.OleDb.OleDbParameter("Delivered", System.Data.OleDb.OleDbType.[Boolean], 2, "Delivered"), New System.Data.OleDb.OleDbParameter("Paid", System.Data.OleDb.OleDbType.[Boolean], 2, "Paid"), New System.Data.OleDb.OleDbParameter("Void", System.Data.OleDb.OleDbType.[Boolean], 2, "Void"), New System.Data.OleDb.OleDbParameter("NameID", System.Data.OleDb.OleDbType.[Integer], 0, "NameID"), New System.Data.OleDb.OleDbParameter("TableName", System.Data.OleDb.OleDbType.WChar, 100, "TableName"), New System.Data.OleDb.OleDbParameter("CustomerID", System.Data.OleDb.OleDbType.[Integer], 0, "CustomerID"), New System.Data.OleDb.OleDbParameter("Dated", System.Data.OleDb.OleDbType.[Date], 0, "Dated"), New System.Data.OleDb.OleDbParameter("DateDue", System.Data.OleDb.OleDbType.[Date], 0, "DateDue"), New System.Data.OleDb.OleDbParameter("JournalNo", System.Data.OleDb.OleDbType.WChar, 50, "JournalNo"), New System.Data.OleDb.OleDbParameter("UnDepositedGrp", System.Data.OleDb.OleDbType.[Boolean], 2, "UnDepositedGrp"), New System.Data.OleDb.OleDbParameter("DepositedTo", System.Data.OleDb.OleDbType.[Boolean], 2, "DepositedTo"), New System.Data.OleDb.OleDbParameter("ActDepositedTo", System.Data.OleDb.OleDbType.[Integer], 0, "ActDepositedTo"), New System.Data.OleDb.OleDbParameter("ProviderID", System.Data.OleDb.OleDbType.[Integer], 0, "ProviderID"), New System.Data.OleDb.OleDbParameter("TableID", System.Data.OleDb.OleDbType.[Integer], 0, "TableID"), New System.Data.OleDb.OleDbParameter("AmtDue", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "AmtDue", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Opening", System.Data.OleDb.OleDbType.[Boolean], 2, "Opening"), New System.Data.OleDb.OleDbParameter("BillRecd", System.Data.OleDb.OleDbType.[Boolean], 2, "BillRecd"), New System.Data.OleDb.OleDbParameter("FYClosed", System.Data.OleDb.OleDbType.[Boolean], 2, "FYClosed"), New System.Data.OleDb.OleDbParameter("ExchangeRate", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "ExchangeRate", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("CompanyID", System.Data.OleDb.OleDbType.[Integer], 0, "CompanyID"), New System.Data.OleDb.OleDbParameter("StaffID", System.Data.OleDb.OleDbType.[Integer], 0, "StaffID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_JournalID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "JournalID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'conDB
        '
        Me.conDB.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\AppData\Accounts.ac" & _
            "cdb;Persist Security Info=True;Jet OLEDB:Database Password={K^T#S-5)x?$]cG/2qM"
        '
        'cmdJournalInsert
        '
        Me.cmdJournalInsert.CommandText = resources.GetString("cmdJournalInsert.CommandText")
        Me.cmdJournalInsert.Connection = Me.conDB
        Me.cmdJournalInsert.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("PONo", System.Data.OleDb.OleDbType.WChar, 50, "PONo"), New System.Data.OleDb.OleDbParameter("ChequeNo", System.Data.OleDb.OleDbType.WChar, 50, "ChequeNo"), New System.Data.OleDb.OleDbParameter("TransTypeID", System.Data.OleDb.OleDbType.[Integer], 0, "TransTypeID"), New System.Data.OleDb.OleDbParameter("AccountID", System.Data.OleDb.OleDbType.[Integer], 0, "AccountID"), New System.Data.OleDb.OleDbParameter("DrCrID", System.Data.OleDb.OleDbType.[Integer], 0, "DrCrID"), New System.Data.OleDb.OleDbParameter("TotalAmt", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "TotalAmt", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("AmountPaid", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "AmountPaid", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("AmtDue", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "AmtDue", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("ClassID", System.Data.OleDb.OleDbType.[Integer], 0, "ClassID"), New System.Data.OleDb.OleDbParameter("PymtMethodID", System.Data.OleDb.OleDbType.[Integer], 0, "PymtMethodID"), New System.Data.OleDb.OleDbParameter("Address", System.Data.OleDb.OleDbType.WChar, 100, "Address"), New System.Data.OleDb.OleDbParameter("Memo", System.Data.OleDb.OleDbType.WChar, 255, "Memo"), New System.Data.OleDb.OleDbParameter("CustMsg", System.Data.OleDb.OleDbType.WChar, 255, "CustMsg"), New System.Data.OleDb.OleDbParameter("BillRecd", System.Data.OleDb.OleDbType.[Boolean], 2, "BillRecd"), New System.Data.OleDb.OleDbParameter("Billed", System.Data.OleDb.OleDbType.[Boolean], 2, "Billed"), New System.Data.OleDb.OleDbParameter("Credit", System.Data.OleDb.OleDbType.[Boolean], 2, "Credit"), New System.Data.OleDb.OleDbParameter("InclVAT", System.Data.OleDb.OleDbType.[Boolean], 2, "InclVAT"), New System.Data.OleDb.OleDbParameter("ToBePrinted", System.Data.OleDb.OleDbType.[Boolean], 2, "ToBePrinted"), New System.Data.OleDb.OleDbParameter("Undeposited", System.Data.OleDb.OleDbType.[Boolean], 2, "Undeposited"), New System.Data.OleDb.OleDbParameter("Delivered", System.Data.OleDb.OleDbType.[Boolean], 2, "Delivered"), New System.Data.OleDb.OleDbParameter("Paid", System.Data.OleDb.OleDbType.[Boolean], 2, "Paid"), New System.Data.OleDb.OleDbParameter("Void", System.Data.OleDb.OleDbType.[Boolean], 2, "Void"), New System.Data.OleDb.OleDbParameter("NameID", System.Data.OleDb.OleDbType.[Integer], 0, "NameID"), New System.Data.OleDb.OleDbParameter("TableName", System.Data.OleDb.OleDbType.WChar, 100, "TableName"), New System.Data.OleDb.OleDbParameter("CustomerID", System.Data.OleDb.OleDbType.[Integer], 0, "CustomerID"), New System.Data.OleDb.OleDbParameter("Dated", System.Data.OleDb.OleDbType.[Date], 0, "Dated"), New System.Data.OleDb.OleDbParameter("DateDue", System.Data.OleDb.OleDbType.[Date], 0, "DateDue"), New System.Data.OleDb.OleDbParameter("JournalNo", System.Data.OleDb.OleDbType.WChar, 50, "JournalNo"), New System.Data.OleDb.OleDbParameter("UnDepositedGrp", System.Data.OleDb.OleDbType.[Boolean], 2, "UnDepositedGrp"), New System.Data.OleDb.OleDbParameter("DepositedTo", System.Data.OleDb.OleDbType.[Boolean], 2, "DepositedTo"), New System.Data.OleDb.OleDbParameter("ActDepositedTo", System.Data.OleDb.OleDbType.[Integer], 0, "ActDepositedTo"), New System.Data.OleDb.OleDbParameter("TableID", System.Data.OleDb.OleDbType.[Integer], 0, "TableID"), New System.Data.OleDb.OleDbParameter("Opening", System.Data.OleDb.OleDbType.[Boolean], 2, "Opening"), New System.Data.OleDb.OleDbParameter("ProviderID", System.Data.OleDb.OleDbType.[Integer], 0, "ProviderID"), New System.Data.OleDb.OleDbParameter("Posted", System.Data.OleDb.OleDbType.[Boolean], 2, "Posted"), New System.Data.OleDb.OleDbParameter("FYClosed", System.Data.OleDb.OleDbType.[Boolean], 2, "FYClosed"), New System.Data.OleDb.OleDbParameter("Converted", System.Data.OleDb.OleDbType.[Boolean], 2, "Converted"), New System.Data.OleDb.OleDbParameter("ExchangeRate", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "ExchangeRate", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("ConvertedJID", System.Data.OleDb.OleDbType.[Integer], 0, "ConvertedJID"), New System.Data.OleDb.OleDbParameter("Active", System.Data.OleDb.OleDbType.[Boolean], 2, "Active"), New System.Data.OleDb.OleDbParameter("CompanyID", System.Data.OleDb.OleDbType.[Integer], 0, "CompanyID"), New System.Data.OleDb.OleDbParameter("StaffID", System.Data.OleDb.OleDbType.[Integer], 0, "StaffID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated")})
        '
        'cmdJournalBSUpdate
        '
        Me.cmdJournalBSUpdate.CommandText = resources.GetString("cmdJournalBSUpdate.CommandText")
        Me.cmdJournalBSUpdate.Connection = Me.conDB
        Me.cmdJournalBSUpdate.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("JournalID", System.Data.OleDb.OleDbType.[Integer], 0, "JournalID"), New System.Data.OleDb.OleDbParameter("ItemID", System.Data.OleDb.OleDbType.[Integer], 0, "ItemID"), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 50, "Description"), New System.Data.OleDb.OleDbParameter("Quan", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Quan", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Rate", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Rate", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Amount", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Amount", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("TaxID", System.Data.OleDb.OleDbType.[Integer], 0, "TaxID"), New System.Data.OleDb.OleDbParameter("TaxAmt", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "TaxAmt", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("AccountID", System.Data.OleDb.OleDbType.[Integer], 0, "AccountID"), New System.Data.OleDb.OleDbParameter("DrCrID", System.Data.OleDb.OleDbType.[Integer], 0, "DrCrID"), New System.Data.OleDb.OleDbParameter("TransTypeID", System.Data.OleDb.OleDbType.[Integer], 0, "TransTypeID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_JournalBSID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "JournalBSID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdJournalPLInsert
        '
        Me.cmdJournalPLInsert.CommandText = "INSERT INTO JournalPL" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "                      (JournalID, Description, Amount, Tax" & _
            "ID, TaxAmt, AccountID, DrCrID, LastUpdated)" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "VALUES     (?, ?, ?, ?, ?, ?, ?, ?)" & _
            ""
        Me.cmdJournalPLInsert.Connection = Me.conDB
        Me.cmdJournalPLInsert.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("JournalID", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(19, Byte), CType(0, Byte), "JournalID", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 1024, "Description"), New System.Data.OleDb.OleDbParameter("Amount", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Amount", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("TaxID", System.Data.OleDb.OleDbType.[Integer], 0, "TaxID"), New System.Data.OleDb.OleDbParameter("TaxAmt", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "TaxAmt", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("AccountID", System.Data.OleDb.OleDbType.[Integer], 0, "AccountID"), New System.Data.OleDb.OleDbParameter("DrCrID", System.Data.OleDb.OleDbType.[Integer], 0, "DrCrID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated")})
        '
        'cmdItemsUpdate
        '
        Me.cmdItemsUpdate.CommandText = resources.GetString("cmdItemsUpdate.CommandText")
        Me.cmdItemsUpdate.Connection = Me.conDB
        Me.cmdItemsUpdate.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("ItemTypeID", System.Data.OleDb.OleDbType.[Integer], 0, "ItemTypeID"), New System.Data.OleDb.OleDbParameter("ItemName", System.Data.OleDb.OleDbType.WChar, 50, "ItemName"), New System.Data.OleDb.OleDbParameter("PurchaseDesc", System.Data.OleDb.OleDbType.WChar, 255, "PurchaseDesc"), New System.Data.OleDb.OleDbParameter("SalesDesc", System.Data.OleDb.OleDbType.WChar, 255, "SalesDesc"), New System.Data.OleDb.OleDbParameter("SubItem", System.Data.OleDb.OleDbType.[Boolean], 2, "SubItem"), New System.Data.OleDb.OleDbParameter("ParentItemID", System.Data.OleDb.OleDbType.[Integer], 0, "ParentItemID"), New System.Data.OleDb.OleDbParameter("Cost", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Cost", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("COGSAcID", System.Data.OleDb.OleDbType.[Integer], 0, "COGSAcID"), New System.Data.OleDb.OleDbParameter("PurchaseTaxID", System.Data.OleDb.OleDbType.[Integer], 0, "PurchaseTaxID"), New System.Data.OleDb.OleDbParameter("PrefSellerID", System.Data.OleDb.OleDbType.[Integer], 0, "PrefSellerID"), New System.Data.OleDb.OleDbParameter("SalePrice", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "SalePrice", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("IncAcID", System.Data.OleDb.OleDbType.[Integer], 0, "IncAcID"), New System.Data.OleDb.OleDbParameter("SaleTaxID", System.Data.OleDb.OleDbType.[Integer], 0, "SaleTaxID"), New System.Data.OleDb.OleDbParameter("AssetAcID", System.Data.OleDb.OleDbType.[Integer], 0, "AssetAcID"), New System.Data.OleDb.OleDbParameter("InclVAT", System.Data.OleDb.OleDbType.[Boolean], 2, "InclVAT"), New System.Data.OleDb.OleDbParameter("OnHand", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(10, Byte), CType(2, Byte), "OnHand", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("OnOrder", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(10, Byte), CType(2, Byte), "OnOrder", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("TotalValue", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "TotalValue", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("ValuationID", System.Data.OleDb.OleDbType.[Integer], 0, "ValuationID"), New System.Data.OleDb.OleDbParameter("PymtMethodID", System.Data.OleDb.OleDbType.[Integer], 0, "PymtMethodID"), New System.Data.OleDb.OleDbParameter("DepositedTo", System.Data.OleDb.OleDbType.[Boolean], 2, "DepositedTo"), New System.Data.OleDb.OleDbParameter("BankAcID", System.Data.OleDb.OleDbType.[Integer], 0, "BankAcID"), New System.Data.OleDb.OleDbParameter("SubContracted", System.Data.OleDb.OleDbType.[Boolean], 2, "SubContracted"), New System.Data.OleDb.OleDbParameter("InActive", System.Data.OleDb.OleDbType.[Boolean], 2, "InActive"), New System.Data.OleDb.OleDbParameter("ItemGroup", System.Data.OleDb.OleDbType.[Boolean], 2, "ItemGroup"), New System.Data.OleDb.OleDbParameter("ItemDetails", System.Data.OleDb.OleDbType.WChar, 255, "ItemDetails"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Min", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Min", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Max", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Max", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("CompanyID", System.Data.OleDb.OleDbType.[Integer], 0, "CompanyID"), New System.Data.OleDb.OleDbParameter("ItemCode", System.Data.OleDb.OleDbType.WChar, 255, "ItemCode"), New System.Data.OleDb.OleDbParameter("Original_ItemID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "ItemID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdPaymentUpdate
        '
        Me.cmdPaymentUpdate.CommandText = "UPDATE    Journal" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "SET              AmtDue = ?, Credits = ?, Paid = ?, LastUpdate" & _
            "d = ?" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (JournalID = ?)"
        Me.cmdPaymentUpdate.Connection = Me.conDB
        Me.cmdPaymentUpdate.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("AmtDue", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "AmtDue", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Credits", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Credits", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Paid", System.Data.OleDb.OleDbType.[Boolean], 2, "Paid"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_JournalID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "JournalID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdJournalBSInsert
        '
        Me.cmdJournalBSInsert.CommandText = resources.GetString("cmdJournalBSInsert.CommandText")
        Me.cmdJournalBSInsert.Connection = Me.conDB
        Me.cmdJournalBSInsert.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("JournalID", System.Data.OleDb.OleDbType.[Integer], 0, "JournalID"), New System.Data.OleDb.OleDbParameter("ItemID", System.Data.OleDb.OleDbType.[Integer], 0, "ItemID"), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 50, "Description"), New System.Data.OleDb.OleDbParameter("Quan", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Quan", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Rate", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Rate", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Amount", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Amount", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("TaxID", System.Data.OleDb.OleDbType.[Integer], 0, "TaxID"), New System.Data.OleDb.OleDbParameter("TaxAmt", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "TaxAmt", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("AccountID", System.Data.OleDb.OleDbType.[Integer], 0, "AccountID"), New System.Data.OleDb.OleDbParameter("DrCrID", System.Data.OleDb.OleDbType.[Integer], 0, "DrCrID"), New System.Data.OleDb.OleDbParameter("TransTypeID", System.Data.OleDb.OleDbType.[Integer], 0, "TransTypeID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated")})
        '
        'cmdJournalPLUpdate
        '
        Me.cmdJournalPLUpdate.CommandText = "UPDATE    JournalPL" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "SET              JournalID = ?, Description = ?, Amount = ?," & _
            " TaxID = ?, TaxAmt = ?, AccountID = ?, DrCrID = ?, LastUpdated = ?" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (J" & _
            "ournalPLID = ?)"
        Me.cmdJournalPLUpdate.Connection = Me.conDB
        Me.cmdJournalPLUpdate.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("JournalID", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(19, Byte), CType(0, Byte), "JournalID", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 1024, "Description"), New System.Data.OleDb.OleDbParameter("Amount", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Amount", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("TaxID", System.Data.OleDb.OleDbType.[Integer], 0, "TaxID"), New System.Data.OleDb.OleDbParameter("TaxAmt", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "TaxAmt", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("AccountID", System.Data.OleDb.OleDbType.[Integer], 0, "AccountID"), New System.Data.OleDb.OleDbParameter("DrCrID", System.Data.OleDb.OleDbType.[Integer], 0, "DrCrID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_JournalPLID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "JournalPLID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdPostNew
        '
        Me.cmdPostNew.CommandText = resources.GetString("cmdPostNew.CommandText")
        Me.cmdPostNew.Connection = Me.conDB
        Me.cmdPostNew.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("JournalID", System.Data.OleDb.OleDbType.[Integer], 0, "JournalID"), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 255, "Description"), New System.Data.OleDb.OleDbParameter("JournalBSID", System.Data.OleDb.OleDbType.[Integer], 0, "JournalBSID"), New System.Data.OleDb.OleDbParameter("JournalPLID", System.Data.OleDb.OleDbType.[Integer], 0, "JournalPLID"), New System.Data.OleDb.OleDbParameter("JournalNo", System.Data.OleDb.OleDbType.WChar, 50, "JournalNo"), New System.Data.OleDb.OleDbParameter("Dated", System.Data.OleDb.OleDbType.[Date], 0, "Dated"), New System.Data.OleDb.OleDbParameter("TransTypeID", System.Data.OleDb.OleDbType.[Integer], 0, "TransTypeID"), New System.Data.OleDb.OleDbParameter("AccountID", System.Data.OleDb.OleDbType.[Integer], 0, "AccountID"), New System.Data.OleDb.OleDbParameter("DrCrID", System.Data.OleDb.OleDbType.[Integer], 0, "DrCrID"), New System.Data.OleDb.OleDbParameter("Amount", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Amount", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Posted", System.Data.OleDb.OleDbType.[Boolean], 2, "Posted"), New System.Data.OleDb.OleDbParameter("ClosedFY", System.Data.OleDb.OleDbType.[Boolean], 2, "ClosedFY"), New System.Data.OleDb.OleDbParameter("NameID", System.Data.OleDb.OleDbType.[Integer], 0, "NameID"), New System.Data.OleDb.OleDbParameter("TableID", System.Data.OleDb.OleDbType.[Integer], 0, "TableID"), New System.Data.OleDb.OleDbParameter("TableName", System.Data.OleDb.OleDbType.WChar, 100, "TableName"), New System.Data.OleDb.OleDbParameter("StaffID", System.Data.OleDb.OleDbType.[Integer], 0, "StaffID"), New System.Data.OleDb.OleDbParameter("ExchangeRate", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(18, Byte), CType(2, Byte), "ExchangeRate", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("CurrencyID", System.Data.OleDb.OleDbType.[Integer], 0, "CurrencyID"), New System.Data.OleDb.OleDbParameter("Active", System.Data.OleDb.OleDbType.[Integer], 0, "Active"), New System.Data.OleDb.OleDbParameter("CompanyID", System.Data.OleDb.OleDbType.[Integer], 0, "CompanyID"), New System.Data.OleDb.OleDbParameter("ClassID", System.Data.OleDb.OleDbType.[Integer], 0, "ClassID"), New System.Data.OleDb.OleDbParameter("ActivityID", System.Data.OleDb.OleDbType.[Integer], 0, "ActivityID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated")})
        '
        'cmdItemGroupInsert
        '
        Me.cmdItemGroupInsert.CommandText = "INSERT INTO ItemGroup" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "                      (GroupID, itemInGroupID, Tax, Descri" & _
            "ption, Quantity, LastUpdated)" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "VALUES     (?, ?, ?, ?, ?, ?)"
        Me.cmdItemGroupInsert.Connection = Me.conDB
        Me.cmdItemGroupInsert.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("GroupID", System.Data.OleDb.OleDbType.[Integer], 0, "GroupID"), New System.Data.OleDb.OleDbParameter("itemInGroupID", System.Data.OleDb.OleDbType.[Integer], 0, "itemInGroupID"), New System.Data.OleDb.OleDbParameter("Tax", System.Data.OleDb.OleDbType.[Integer], 0, "Tax"), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.[Integer], 0, "Description"), New System.Data.OleDb.OleDbParameter("Quantity", System.Data.OleDb.OleDbType.[Integer], 0, "Quantity"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated")})
        '
        'cmdPostUpdate
        '
        Me.cmdPostUpdate.CommandText = resources.GetString("cmdPostUpdate.CommandText")
        Me.cmdPostUpdate.Connection = Me.conDB
        Me.cmdPostUpdate.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("JournalID", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(19, Byte), CType(0, Byte), "JournalID", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 1024, "Description"), New System.Data.OleDb.OleDbParameter("JournalBSID", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(19, Byte), CType(0, Byte), "JournalBSID", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("JournalPLID", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(19, Byte), CType(0, Byte), "JournalPLID", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("JournalNo", System.Data.OleDb.OleDbType.WChar, 1024, "JournalNo"), New System.Data.OleDb.OleDbParameter("Dated", System.Data.OleDb.OleDbType.[Date], 0, "Dated"), New System.Data.OleDb.OleDbParameter("TransTypeID", System.Data.OleDb.OleDbType.[Integer], 0, "TransTypeID"), New System.Data.OleDb.OleDbParameter("AccountID", System.Data.OleDb.OleDbType.[Integer], 0, "AccountID"), New System.Data.OleDb.OleDbParameter("DrCrID", System.Data.OleDb.OleDbType.[Integer], 0, "DrCrID"), New System.Data.OleDb.OleDbParameter("Amount", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Amount", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Posted", System.Data.OleDb.OleDbType.SmallInt, 0, "Posted"), New System.Data.OleDb.OleDbParameter("ClosedFY", System.Data.OleDb.OleDbType.SmallInt, 0, "ClosedFY"), New System.Data.OleDb.OleDbParameter("NameID", System.Data.OleDb.OleDbType.[Integer], 0, "NameID"), New System.Data.OleDb.OleDbParameter("TableID", System.Data.OleDb.OleDbType.[Integer], 0, "TableID"), New System.Data.OleDb.OleDbParameter("TableName", System.Data.OleDb.OleDbType.WChar, 1024, "TableName"), New System.Data.OleDb.OleDbParameter("StaffID", System.Data.OleDb.OleDbType.[Integer], 0, "StaffID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_ActPostID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "ActPostID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdItemsInsert
        '
        Me.cmdItemsInsert.CommandText = resources.GetString("cmdItemsInsert.CommandText")
        Me.cmdItemsInsert.Connection = Me.conDB
        Me.cmdItemsInsert.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("ItemTypeID", System.Data.OleDb.OleDbType.[Integer], 0, "ItemTypeID"), New System.Data.OleDb.OleDbParameter("ItemName", System.Data.OleDb.OleDbType.WChar, 50, "ItemName"), New System.Data.OleDb.OleDbParameter("PurchaseDesc", System.Data.OleDb.OleDbType.WChar, 255, "PurchaseDesc"), New System.Data.OleDb.OleDbParameter("SalesDesc", System.Data.OleDb.OleDbType.WChar, 255, "SalesDesc"), New System.Data.OleDb.OleDbParameter("SubItem", System.Data.OleDb.OleDbType.[Boolean], 2, "SubItem"), New System.Data.OleDb.OleDbParameter("ParentItemID", System.Data.OleDb.OleDbType.[Integer], 0, "ParentItemID"), New System.Data.OleDb.OleDbParameter("Cost", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Cost", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("COGSAcID", System.Data.OleDb.OleDbType.[Integer], 0, "COGSAcID"), New System.Data.OleDb.OleDbParameter("PurchaseTaxID", System.Data.OleDb.OleDbType.[Integer], 0, "PurchaseTaxID"), New System.Data.OleDb.OleDbParameter("PrefSellerID", System.Data.OleDb.OleDbType.[Integer], 0, "PrefSellerID"), New System.Data.OleDb.OleDbParameter("SalePrice", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "SalePrice", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("IncAcID", System.Data.OleDb.OleDbType.[Integer], 0, "IncAcID"), New System.Data.OleDb.OleDbParameter("SaleTaxID", System.Data.OleDb.OleDbType.[Integer], 0, "SaleTaxID"), New System.Data.OleDb.OleDbParameter("AssetAcID", System.Data.OleDb.OleDbType.[Integer], 0, "AssetAcID"), New System.Data.OleDb.OleDbParameter("InclVAT", System.Data.OleDb.OleDbType.[Boolean], 2, "InclVAT"), New System.Data.OleDb.OleDbParameter("OnHand", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(10, Byte), CType(2, Byte), "OnHand", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("OnOrder", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(10, Byte), CType(2, Byte), "OnOrder", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("TotalValue", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "TotalValue", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("ValuationID", System.Data.OleDb.OleDbType.[Integer], 0, "ValuationID"), New System.Data.OleDb.OleDbParameter("PymtMethodID", System.Data.OleDb.OleDbType.[Integer], 0, "PymtMethodID"), New System.Data.OleDb.OleDbParameter("DepositedTo", System.Data.OleDb.OleDbType.[Boolean], 2, "DepositedTo"), New System.Data.OleDb.OleDbParameter("BankAcID", System.Data.OleDb.OleDbType.[Integer], 0, "BankAcID"), New System.Data.OleDb.OleDbParameter("SubContracted", System.Data.OleDb.OleDbType.[Boolean], 2, "SubContracted"), New System.Data.OleDb.OleDbParameter("InActive", System.Data.OleDb.OleDbType.[Boolean], 2, "InActive"), New System.Data.OleDb.OleDbParameter("ItemGroup", System.Data.OleDb.OleDbType.[Boolean], 2, "ItemGroup"), New System.Data.OleDb.OleDbParameter("ItemDetails", System.Data.OleDb.OleDbType.WChar, 255, "ItemDetails"), New System.Data.OleDb.OleDbParameter("Min", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Min", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Max", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(21, Byte), CType(2, Byte), "Max", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("StockInHandID", System.Data.OleDb.OleDbType.[Integer], 0, "StockInHandID"), New System.Data.OleDb.OleDbParameter("StockInTransID", System.Data.OleDb.OleDbType.[Integer], 0, "StockInTransID"), New System.Data.OleDb.OleDbParameter("CompanyID", System.Data.OleDb.OleDbType.[Integer], 0, "CompanyID"), New System.Data.OleDb.OleDbParameter("ItemCode", System.Data.OleDb.OleDbType.WChar, 255, "ItemCode"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated")})
        '
        'cmdItemGroupUpdate
        '
        Me.cmdItemGroupUpdate.CommandText = "UPDATE    ItemGroup" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "SET              GroupID = ?, itemInGroupID = ?, Tax = ?, De" & _
            "scription = ?, Quantity = ?, LastUpdated = ?" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (ItemGroupID = ?)"
        Me.cmdItemGroupUpdate.Connection = Me.conDB
        Me.cmdItemGroupUpdate.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("GroupID", System.Data.OleDb.OleDbType.[Integer], 0, "GroupID"), New System.Data.OleDb.OleDbParameter("itemInGroupID", System.Data.OleDb.OleDbType.[Integer], 0, "itemInGroupID"), New System.Data.OleDb.OleDbParameter("Tax", System.Data.OleDb.OleDbType.[Integer], 0, "Tax"), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.[Integer], 0, "Description"), New System.Data.OleDb.OleDbParameter("Quantity", System.Data.OleDb.OleDbType.[Integer], 0, "Quantity"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_ItemGroupID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "ItemGroupID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'OleDbCommand1
        '
        Me.OleDbCommand1.CommandText = resources.GetString("OleDbCommand1.CommandText")
        Me.OleDbCommand1.Connection = Me.conDB
        Me.OleDbCommand1.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("AccountTypeID", System.Data.OleDb.OleDbType.[Integer], 0, "AccountTypeID")})
        '
        'cmdGetJournalSavedID
        '
        Me.cmdGetJournalSavedID.CommandText = "SELECT     MAX(JournalID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Journal"
        Me.cmdGetJournalSavedID.Connection = Me.conDB
        '
        'cmdGetJournalBSSavedID
        '
        Me.cmdGetJournalBSSavedID.CommandText = "SELECT     MAX(JournalBSID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         JournalBS"
        Me.cmdGetJournalBSSavedID.Connection = Me.conDB
        '
        'cmdGetJournalPLSavedID
        '
        Me.cmdGetJournalPLSavedID.CommandText = "SELECT     MAX(JournalPLID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         JournalPL"
        Me.cmdGetJournalPLSavedID.Connection = Me.conDB
        '
        'cmdGetItemSavedID
        '
        Me.cmdGetItemSavedID.CommandText = "SELECT     MAX(ItemID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Items"
        Me.cmdGetItemSavedID.Connection = Me.conDB
        '
        'cmdGetAccountSavedID
        '
        Me.cmdGetAccountSavedID.CommandText = "SELECT     MAX(AccountID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Accounts"
        Me.cmdGetAccountSavedID.Connection = Me.conDB
        '
        'cmdGetCustomerSavedID
        '
        Me.cmdGetCustomerSavedID.CommandText = "SELECT     MAX(CustomerID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Customer"
        Me.cmdGetCustomerSavedID.Connection = Me.conDB
        '
        'cmdGetSupplierSavedID
        '
        Me.cmdGetSupplierSavedID.CommandText = "SELECT     MAX(ProviderID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Provider"
        Me.cmdGetSupplierSavedID.Connection = Me.conDB
        '
        'cmdGetEmployeeSavedID
        '
        Me.cmdGetEmployeeSavedID.CommandText = "SELECT        MAX(EmployeeID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM            Employee"
        Me.cmdGetEmployeeSavedID.Connection = Me.conDB
        '
        'cmdGetSlipSavedID
        '
        Me.cmdGetSlipSavedID.CommandText = "SELECT        MAX(SlipID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM            PayslipItems"
        Me.cmdGetSlipSavedID.Connection = Me.conDB
        '
        'cmdGetSalesNewID
        '
        Me.cmdGetSalesNewID.CommandText = "SELECT     MAX(SalesID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Sales"
        Me.cmdGetSalesNewID.Connection = Me.conDB
        '
        'cmdGetProductNewID
        '
        Me.cmdGetProductNewID.CommandText = "SELECT     MAX(ProductID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Product"
        Me.cmdGetProductNewID.Connection = Me.conDB
        '
        'cmdGetReconciliationSavedID
        '
        Me.cmdGetReconciliationSavedID.CommandText = "SELECT        MAX(ReconcileID) AS NewID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM            Reconciliation"
        Me.cmdGetReconciliationSavedID.Connection = Me.conDB

    End Sub
    Friend WithEvents cmdJournalUpdate As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdJournalInsert As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdJournalBSUpdate As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdJournalPLInsert As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdItemsUpdate As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdPaymentUpdate As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdJournalBSInsert As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdJournalPLUpdate As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdPostNew As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdItemGroupInsert As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdPostUpdate As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdItemsInsert As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdItemGroupUpdate As System.Data.OleDb.OleDbCommand
    Friend WithEvents OleDbCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents conDB As System.Data.OleDb.OleDbConnection
    Friend WithEvents cmdGetJournalSavedID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetJournalBSSavedID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetJournalPLSavedID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetItemSavedID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetAccountSavedID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetCustomerSavedID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetSupplierSavedID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetEmployeeSavedID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetSlipSavedID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetSalesNewID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetProductNewID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdGetReconciliationSavedID As System.Data.OleDb.OleDbCommand

End Class
