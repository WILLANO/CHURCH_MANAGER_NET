Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Data.SqlClient


Public Class ItemDepreciationDetail

#Region "VariablesDeclaration"

    Dim fc As New FillClass
    Dim MemberID As Integer = 0
    Dim CurrencyID As Integer = 1
    Dim MemberLoanID As Integer = 0
    Dim PLSaved As Integer = 0
    Dim BSSaved As Integer = 0
    Dim saved As Integer = 0
    Dim ExRate As Integer = 1
    Dim ExRateDir As Boolean
    Dim Locked As Boolean
    Dim ItemID As Integer = 0
    Dim isLeased As Boolean = False
    Dim LeaseStartDate As DateTime
    Dim LeaseEndDate As DateTime
    Dim StartingBookValue As Integer = 0
    Dim AccumulatedDepreciation As Integer = 0
    Dim CurrentBookValue As Integer = 0
    Dim UsefulLife As Integer = 0
    Dim SalvageValue As Integer = 0
    Dim UsefulLifeUnits As Integer = 0
    Dim RemainingLife As Integer = 0
    Dim DepreciationMethodID As Integer = 0
    Dim Dated As DateTime
    Dim StartDate As DateTime
    Dim EndDate As DateTime
    Dim DepreciationAccountID As Integer = 0
    Dim DepreciationRate As Integer = 0
    Dim DepreciationExpense As Integer = 0
    Dim myGuid As String = String.Empty
    Dim LastUpdated As DateTime
    Dim ReturnNewID As Boolean = False
    Dim RecordNoFld As String = String.Empty

    Dim hasActive As Boolean = False 'Active Bit type Column should be named _Active; True if column exist
    Dim hasAudit As Boolean = False 'Audit Bit type Column should be named _Audit; True if column exist
    Dim hasAccess As Boolean = False 'Access Bit type Column should be named _Access; True if column exist
    Dim hasNote As Boolean = False 'Notes Bit type Column should be named _Notes; True if column exist
    Dim openForm As Boolean = False
    Dim frmShown As Boolean = False
    Dim frmClosing As Boolean = False
    Dim isClone As Boolean = False
    Dim Proc As String = String.Empty
    Private isDirty As Boolean = False
    Dim hasChanged As Integer = 0
    Dim myPrec As Integer
    Dim myDec As Integer = 0

    Dim newTableName As String = String.Empty
    Dim docFolder As String = AppPath & "\ItemDepreciationDocs\"
    Dim newFile As String = String.Empty
    Public _myParent As Integer = 0



#End Region

#Region "JournalVariables"
    Dim JournalID As Integer = 0
    'Dim myGUID As String = String.Empty
    'Dim Dated As DateTime 
    Dim DateDue As DateTime
    Dim JournalNo As String = String.Empty
    Dim PONo As String = String.Empty
    Dim ChequeNo As String = String.Empty
    Dim TransTypeID As Integer = 0
    Dim TransOwnerID As Integer = 1

    Dim IncAcID As Integer = 1
    Dim COGSAcID As Integer = 1
    Dim AssetAcID As Integer = 1
    Dim TransitInAcID As Integer = 1
    Dim TransitOutAcID As Integer = 1

    Dim UnDepositedGrp As Boolean = False
    Dim DepositedTo As Boolean = False
    Dim ActDepositedTo As Integer = 0
    Dim DrCrID As Integer = 0
    Dim TotalAmt As Decimal = 0
    Dim SupplierID As Integer = 1
    Dim CustomerID As Integer = 1
    Dim EmployeeID As Integer = 1

    Dim BranchID As Integer = 1
    Dim NonDCID As Boolean = False
    Dim DrCrActionID As Integer = 0
    Dim PayBal As Decimal = 0
    Dim DrCrBal As Decimal = 0
    Dim DelBal As Decimal = 0
    Dim Report As Boolean = False
    Dim AssetBSID As Integer = 1
    Dim AssetPLID As Integer = 1

    Dim QuanBudget As Decimal = 0
    Dim RateBudget As Decimal = 0
    Dim SalePriceBudget As Decimal = 0
    Dim ItemManufactureCostID As Integer = 0
    Dim isTaxRemitted As Boolean = False
    Dim PackagingDescription As String = String.Empty

    Dim TenantID As Integer = 1
    Dim LandLordID As Integer = 1
    Dim StudentID As Integer = 1
    Dim HoldingCoID As Integer = 1
    Dim TeacherID As Integer = 1
    Dim DonorID As Integer = 1
    Dim GranteeID As Integer = 1
    Dim PatientID As Integer = 1
    Dim DoctorID As Integer = 1
    Dim SlipID As Integer = 1
    Dim BulkTypeID As Integer = 1
    Dim BillToID As Integer = 1
    Dim AuditedByID As Integer = 1
    Dim AuditTrail As String = String.Empty
    Dim StudentYearTermClassStreamID As Integer = 1
    Dim BudgetID As Integer = 1
    Dim isRemmitted As Boolean = False
    Dim ReconcileID As Integer = 1
    Dim ClosedFY As Boolean = False
    Dim BankRate As Decimal = 1
    'Dim MemberID As Integer = 0
    Dim AmountPaid As Decimal = 0
    Dim Balance As Decimal = 0
    Dim AmtDue As Decimal = 0
    Dim RelatedBS As String = String.Empty
    Dim Credits As Decimal = 0
    Dim CreditsBF As Decimal = 0
    Dim Payment As Decimal = 0
    Dim AccountID As Integer = 0
    'Dim BankAccountID As Integer = 1
    Dim ClassID As Integer = 1
    Dim PayMethodID As Integer = 1
    Dim Address As String = String.Empty
    Dim Memo As String = String.Empty
    Dim CustMsg As String = String.Empty
    Dim BillRecd As Boolean = False
    Dim Billed As Boolean = False
    Dim Credit As Boolean = False
    Dim ToBePrinted As Boolean = False
    Dim Undeposited As Boolean = False
    Dim Delivered As Boolean = False
    Dim Paid As Boolean = False
    Dim Void As Boolean = False
    Dim Refundable As Boolean = False
    Dim Refunded As Boolean = False
    Dim ListPos As String = String.Empty
    Dim UserID As Integer = LoginUserRoleID
    Dim Reconciled As Boolean = False
    Dim Opening As Boolean = False
    Dim Posted As Boolean = False
    Dim FYClosed As Boolean = False
    Dim RelatedJournal As String = String.Empty
    Dim Converted As Boolean = False
    Dim IsMemo As Boolean = False
    'Dim ExRate As Decimal = 0
    'Dim CurrencyID As Integer = 0
    'Dim ExRateDir As Boolean = False
    'Dim myCompanyID As Integer = 0'Global variable
    'Dim Locked As Boolean = False
    Dim LoanID As Integer = 1
    Dim SavingID As Integer = 1
    Dim DepositID As Integer = 1
    Dim ShareID As Integer = 1
    Dim Approved As Boolean = False
    Dim isReversed As Boolean = False
    Dim isReverse As Boolean = False
    Dim isRental As Boolean = False
    Dim isCommissionPaid As Boolean = False
    Dim NoteDone As Integer = 0
    Dim AmtTendered As Integer = 0
    Dim ChangeDue As Decimal = 0
    Dim OwnerID As Integer = 1
    Dim InActive As Boolean = False
    'Dim Attachment As String = String.Empty
    'Dim LastUpdated As DateTime 
#End Region

#Region "JournalBSVariables"
    Dim JournalBSID As Integer = 0
    'Dim myGuid As String = String.Empty
    'Dim Dated As DateTime 
    'Dim JournalID As Integer = 0
    'Dim ItemID As Integer = 0
    Dim GroupItemID As Integer = 0
    'Dim AccountID As Integer = 0
    Dim ItemTypeID As Integer = 0
    'Dim TransTypeID As Integer = 0
    Dim Description As String = String.Empty
    Dim Quan As Decimal = 0
    Dim Rate As Decimal = 0
    Dim SalePrice As Decimal = 0
    Dim SaleTax As Decimal = 0
    Dim SaleTaxID As Integer = 1
    Dim Amount As Decimal = 0
    Dim TaxID As Integer = 0
    Dim TaxRate As Decimal = 0
    Dim TaxAmt As Decimal = 0
    'Dim CurrencyID As Integer = 0
    'Dim ExRate As Decimal = 0
    'Dim ExRateDir As Boolean = False
    Dim QuanBal As Decimal = 1
    Dim QuanDelivered As Decimal = 0
    Dim QuanNow As Decimal = 1
    Dim PackedWeight As Decimal = 0
    Dim PackedVolume As Decimal = 0
    Dim DeliveryModeID As Integer = 0
    Dim MemberShareID As Integer = 1
    Dim MemberSavingID As Integer = 1
    Dim PatientVisitID As Integer = 1
    Dim StudentYearTermID As Integer = 1
    Dim MemberDepositID As Integer = 1
    Dim ProductShareID As Decimal = 1
    Dim PropertyID As Integer = 1
    Dim UnitID As Integer = 1
    Dim SectionID As Integer = 1
    ' Dim BranchID As Integer = 1
    Dim FrequencyBudget As Decimal = 0
    'Dim RateBudget As Decimal = 0

    Dim isMemorised As Boolean = False
    Dim isServiceFund As Boolean = False
    Dim isLegalFee As Boolean = False
    Dim isGoodwillFee As Boolean = False
    Dim isRemitted As Boolean = False
    Dim BillCleared As Boolean = False
    Dim AmtRemitted As Double = 0.0
    Dim isLetFee As Boolean = False
    Dim isOtherInvoices As Boolean = False
    Dim isMgtComm As Boolean = False
    Dim isCollComm As Boolean = False
    Dim isPenalty As Boolean = False
    Dim NextPenaltyDate As DateTime = AppDate
    Dim Agency As Double = 0.0
    Dim Commission As Double = 0.0
    Dim RemitDue As Double = 0.0
    Dim FromDate As DateTime = AppDate
    Dim ToDate As DateTime = AppDate
    Dim PenaltyAnn As Integer = 0
    Dim PenaltyChargeable As Boolean = False
    'Dim isRental As Boolean = False
    Dim penaltyDate As DateTime = AppDate
    Dim DepositCrM As Boolean = False
    Dim isOpeningBal As Boolean = False
    Dim BillID As Integer = False
    Dim SFAccountID As Integer = 0

    Dim BPPackSize As Integer = 1
    Dim MeasureFromID As Integer = 1
    Dim ConverseRateID As Integer = 1
    Dim MeasureRate As Integer = 1
    Dim ConverseDir As Boolean = False

    'Dim Reconciled As Boolean = False
    'Dim LastUpdated As DateTime 

    'Dim MemberDepositID As Integer = 1 'for tracking application fee to the deposits account

#End Region

#Region "JournalPLVariables"

    Dim JournalPLID As Integer = 0
    'Dim Description As String = String.Empty
    'Dim myGuid As String = String.Empty
    'Dim JournalID As Integer = 0
    'Dim ItemID As Integer = 0
    Dim Frequency As Decimal = 0

    Dim OHCost As Decimal = 0
    Dim ItemExpAcName As String = String.Empty

    'Dim Rate As Decimal = 0
    'Dim Amount As Decimal = 0
    'Dim TaxID As Integer = 0
    'Dim TaxRate As Decimal = 0
    'Dim TaxAmt As Decimal = 0
    'Dim CurrencyID As Decimal = 0
    'Dim ExRate As Decimal = 0
    'Dim ExRateDir As Boolean = False
    'Dim AccountID As Integer = 0
    'Dim DrCrID As Integer = 0
    'Dim TransTypeID As Integer = 0
    'Dim Dated As DateTime 
    'Dim Reconciled As Boolean = False
    Dim IsProposal As Decimal = 0
    Dim IsDonorBudget As Decimal = 0
    Dim isOwnerBudget As Boolean = False
    Dim BasisID As Integer = 0
    Dim AmtAllocated As Decimal = 0
    Dim GrantID As Decimal = 0
    Dim LevelID As Decimal = 0
    Dim GrantCode As String = String.Empty
    'Dim AmtDue As Decimal = 0
    Dim BudgetLine As Decimal = 0
    Dim ObjectiveID As Decimal = 1
    Dim ProjectID As Decimal = 1
    Dim ActivityID As Decimal = 1
    Dim BudgetCode As Integer = 0
    'Dim ListPos As String = String.Empty
    'Dim UserID As Integer = 0
    'Dim LastUpdated As DateTime 
#End Region

    Private _isImport As Boolean
    Private _DepreciationID As Integer
    Dim isFKV As Boolean = False
    Public Property DepreciationID() As Integer
        Get
            Return _DepreciationID
        End Get
        Set(ByVal value As Integer)
            _DepreciationID = value
        End Set
    End Property

    Property myParent As Integer
        Get
            myParent = _myParent
        End Get
        Set(ByVal value As Integer)
            _myParent = value
        End Set
    End Property

    Public Property isImport() As Boolean
        Get
            Return _isImport
        End Get
        Set(ByVal value As Boolean)
            _isImport = value
        End Set
    End Property

    ''' <summary>
    ''' Load and set defaults of the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemDepreciationDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If hasNote Then Me.NoteButton.Visible = True
        Call DAddHandlers()

        '  If Me.Tag IsNot Nothing Then If Me.Tag > 0 Then DepreciationID = Me.Tag
        Call ResetForm()

        'Call CheckActive()

    End Sub

    ''' <summary>
    ''' Resets Form Control values
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ResetControls()

        ItemID = 0
        Me.ItemIDComboBox.Tag = Nothing
        Me.ItemIDComboBox.SelectedIndex = -1
        Me.isLeasedCheckBox.Checked = False
        Me.LeaseStartDateDateTimePicker.Value = Date.Now()
        Me.LeaseEndDateDateTimePicker.Value = Date.Now()
        Me.StartingBookValueTextBox.Text = 0
        Me.AccumulatedDepreciationTextBox.Text = 0
        Me.CurrentBookValueTextBox.Text = 0
        Me.UsefulLifeTextBox.Text = 0
        Me.SalvageValueTextBox.Text = 0
        Me.UsefulLifeUnitsTextBox.Text = 0
        Me.RemainingLifeTextBox.Text = 0
        DepreciationMethodID = 0
        Me.DepreciationMethodIDComboBox.Tag = Nothing
        Me.DepreciationMethodIDComboBox.SelectedIndex = -1
        Me.DatedDateTimePicker.Value = AppDate
        Me.StartDateDateTimePicker.Value = Date.Now().AddYears(-1)
        Me.EndDateDateTimePicker.Value = Date.Now()
        DepreciationAccountID = 0
        Me.DepreciationAccountIDComboBox.Tag = Nothing
        Me.DepreciationAccountIDComboBox.SelectedIndex = -1
        Me.DepreciationRateTextBox.Text = 0
        Me.DepreciationExpenseTextBox.Text = 0

        Me.LeaseStartDateDateTimePicker.Enabled = False
        Me.LeaseEndDateDateTimePicker.Enabled = False

        myGuid = ""

    End Sub

    ''' <summary>
    ''' Resets Form Control Database values
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ResetForm()

        Call ResetControls()
       

        Dim mySQL As String = String.Empty
        Dim cmd As Object = Nothing
        Dim dr As Object = Nothing
        Dim odr As Object = Nothing

        If DepreciationID > 0 Then
            'mySQL = "SELECT [DepreciationID], [ItemID], [isLeased], [LeaseStartDate], [LeaseEndDate], [StartingBookValue], [AccumulatedDepreciation], [CurrentBookValue], [UsefulLife], [SalvageValue], [UsefulLifeUnits], [RemainingLife], [DepreciationMethodID], [Dated], [StartDate], [EndDate], [DepreciationAccountID], [DepreciationRate], [DepreciationExpense], [myGuid], [LastUpdated] FROM [ItemDepreciation] WHERE [DepreciationID] = " & DepreciationID
            mySQL = "SELECT * FROM [ItemDepreciation] WHERE [DepreciationID] = " & DepreciationID

            Try

                'select the database type here...
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
                dr = CType(odr, OleDbDataReader) 'type conversion, however it is still not invoking intellisense...

                'main code is now independent of database type
                dr = cmd.ExecuteReader()

                While dr.Read

                    If Not IsDBNull(dr("ItemID")) Then ItemID = CInt(dr("ItemID"))
                    If Not IsDBNull(dr("isLeased")) Then Me.isLeasedCheckBox.Checked = dr("isLeased")
                    If Not IsDBNull(dr("LeaseStartDate")) Then Me.LeaseStartDateDateTimePicker.Value = dr("LeaseStartDate")
                    If Not IsDBNull(dr("LeaseEndDate")) Then Me.LeaseEndDateDateTimePicker.Value = dr("LeaseEndDate")
                    If Not IsDBNull(dr("StartingBookValue")) Then Me.StartingBookValueTextBox.Text = CDec(dr("StartingBookValue"))
                    If Not IsDBNull(dr("AccumulatedDepreciation")) Then Me.AccumulatedDepreciationTextBox.Text = CDec(dr("AccumulatedDepreciation"))
                    If Not IsDBNull(dr("CurrentBookValue")) Then Me.CurrentBookValueTextBox.Text = CDec(dr("CurrentBookValue"))
                    If Not IsDBNull(dr("UsefulLife")) Then Me.UsefulLifeTextBox.Text = CDec(dr("UsefulLife"))
                    If Not IsDBNull(dr("SalvageValue")) Then Me.SalvageValueTextBox.Text = CDec(dr("SalvageValue"))
                    If Not IsDBNull(dr("UsefulLifeUnits")) Then Me.UsefulLifeUnitsTextBox.Text = CDec(dr("UsefulLifeUnits"))
                    If Not IsDBNull(dr("RemainingLife")) Then Me.RemainingLifeTextBox.Text = CDec(dr("RemainingLife"))
                    If Not IsDBNull(dr("DepreciationMethodID")) Then DepreciationMethodID = CInt(dr("DepreciationMethodID"))
                    If Not IsDBNull(dr("Dated")) Then Me.DatedDateTimePicker.Value = dr("Dated")
                    If Not IsDBNull(dr("StartDate")) Then Me.StartDateDateTimePicker.Value = dr("StartDate")
                    If Not IsDBNull(dr("EndDate")) Then Me.EndDateDateTimePicker.Value = dr("EndDate")
                    If Not IsDBNull(dr("DepreciationAccountID")) Then DepreciationAccountID = CInt(dr("DepreciationAccountID"))
                    If Not IsDBNull(dr("DepreciationRate")) Then Me.DepreciationRateTextBox.Text = CDec(dr("DepreciationRate"))
                    If Not IsDBNull(dr("DepreciationExpense")) Then Me.DepreciationExpenseTextBox.Text = CDec(dr("DepreciationExpense"))
                    If Not IsDBNull(dr("myGuid")) Then myGuid = dr("myGuid")


                End While

            Catch ex As Exception

                'close depending on the database type
                If con.State = ConnectionState.Open Then con.Close()
            Finally

                If Not cmd Is Nothing Then cmd.Dispose()
                If Not dr Is Nothing Then dr = Nothing
                'close depending on the database type
                If con.State = ConnectionState.Open Then con.Close()

            End Try

        End If

        If Me.Text.Contains(" : Clone") Then
            DepreciationID = 0
            myGuid = ""
        End If

        'foreign key values here...
        Call FillComboBoxes(Me.ItemIDComboBox)
        Call FillComboBoxes(Me.DepreciationMethodIDComboBox)
        Call FillComboBoxes(Me.DepreciationAccountIDComboBox)

        'enable editbuttons here...
        Me.ItemIDEditButton.Enabled = ItemID > 0
        Me.DepreciationMethodIDEditButton.Enabled = DepreciationMethodID > 0
        Me.DepreciationAccountIDEditButton.Enabled = DepreciationAccountID > 0

        If Me.Text.Contains(" : Clone") Then
            DepreciationID = 0
            myGuid = ""
        End If

        'formated values here...
        FormatMe(Me.StartingBookValueTextBox)
        FormatMe(Me.AccumulatedDepreciationTextBox)
        FormatMe(Me.CurrentBookValueTextBox)
        FormatMe(Me.UsefulLifeTextBox)
        FormatMe(Me.SalvageValueTextBox)
        FormatMe(Me.UsefulLifeUnitsTextBox)
        FormatMe(Me.RemainingLifeTextBox)
        FormatMe(Me.DepreciationRateTextBox)
        FormatMe(Me.DepreciationExpenseTextBox)

        'load images here...


    End Sub

    ''' <summary>
    ''' Fills the specified ComboBox
    ''' </summary>
    ''' <param name="combo"></param>
    ''' <remarks></remarks>
    Private Sub FillComboBoxes(ByVal combo As ComboBox)

        Select Case combo.Name
            Case Me.ItemIDComboBox.Name
                fc.FillCombo(Me.ItemIDComboBox, "Items", "ItemID", ItemID, "ItemName", "CompanyID = " & myCompanyID & " AND ItemTypeID = 3")
            Case Me.DepreciationMethodIDComboBox.Name
                fc.FillCombo(Me.DepreciationMethodIDComboBox, "ItemDepreciationMethod", "DepreciationMethodID", DepreciationMethodID, "DepreciationMethod")
            Case Me.DepreciationAccountIDComboBox.Name
                fc.FillCombo(Me.DepreciationAccountIDComboBox, "Account", "AccountID", DepreciationAccountID, "Account", "AccountTypeID IN (11,12)")
        End Select

    End Sub

    ''' <summary>
    ''' Validates frmShow to true when all controls of the form have been initialised; Used to control when to call other procedures
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemDepreciationDetail_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown
        frmShown = True
    End Sub


    ''' <summary>
    ''' Adds Handlers for the Controls: GotFocus, Click, DoubleClick, KeyUp, CheckedChanged
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub DAddHandlers()

        'AddHandler ItemIDComboBox.GotFocus, AddressOf ControlAction
        AddHandler ItemIDComboBox.SelectedIndexChanged, AddressOf ControlAction
        AddHandler ItemIDSearchButton.Click, AddressOf ControlAction
        AddHandler ItemIDEditButton.Click, AddressOf ControlAction
        AddHandler isLeasedCheckBox.GotFocus, AddressOf ControlAction
        AddHandler isLeasedCheckBox.CheckedChanged, AddressOf ControlAction

        AddHandler LeaseStartDateDateTimePicker.GotFocus, AddressOf ControlAction

        AddHandler LeaseEndDateDateTimePicker.GotFocus, AddressOf ControlAction

        AddHandler StartingBookValueTextBox.GotFocus, AddressOf ControlAction
        AddHandler StartingBookValueTextBox.KeyUp, AddressOf ControlKeyUp
        AddHandler StartingBookValueTextBox.Click, AddressOf ControlAction
        AddHandler StartingBookValueTextBox.DoubleClick, AddressOf ControlAction
        'AddHandler StartingBookValueTextBox.TextChanged, AddressOf ControlAction

        AddHandler AccumulatedDepreciationTextBox.GotFocus, AddressOf ControlAction
        AddHandler AccumulatedDepreciationTextBox.KeyUp, AddressOf ControlKeyUp
        AddHandler AccumulatedDepreciationTextBox.Click, AddressOf ControlAction
        AddHandler AccumulatedDepreciationTextBox.DoubleClick, AddressOf ControlAction
        'AddHandler AccumulatedDepreciationTextBox.TextChanged, AddressOf ControlAction

        AddHandler CurrentBookValueTextBox.GotFocus, AddressOf ControlAction
        AddHandler CurrentBookValueTextBox.KeyUp, AddressOf ControlKeyUp
        AddHandler CurrentBookValueTextBox.Click, AddressOf ControlAction
        AddHandler CurrentBookValueTextBox.DoubleClick, AddressOf ControlAction
        'AddHandler CurrentBookValueTextBox.TextChanged, AddressOf ControlAction

        AddHandler UsefulLifeTextBox.GotFocus, AddressOf ControlAction
        AddHandler UsefulLifeTextBox.KeyUp, AddressOf ControlKeyUp
        AddHandler UsefulLifeTextBox.Click, AddressOf ControlAction
        AddHandler UsefulLifeTextBox.DoubleClick, AddressOf ControlAction
        'AddHandler UsefulLifeTextBox.TextChanged, AddressOf ControlAction

        AddHandler SalvageValueTextBox.GotFocus, AddressOf ControlAction
        AddHandler SalvageValueTextBox.KeyUp, AddressOf ControlKeyUp
        AddHandler SalvageValueTextBox.Click, AddressOf ControlAction
        AddHandler SalvageValueTextBox.DoubleClick, AddressOf ControlAction
        'AddHandler SalvageValueTextBox.TextChanged, AddressOf ControlAction

        AddHandler UsefulLifeUnitsTextBox.GotFocus, AddressOf ControlAction
        AddHandler UsefulLifeUnitsTextBox.KeyUp, AddressOf ControlKeyUp
        AddHandler UsefulLifeUnitsTextBox.Click, AddressOf ControlAction
        AddHandler UsefulLifeUnitsTextBox.DoubleClick, AddressOf ControlAction
        'AddHandler UsefulLifeUnitsTextBox.TextChanged, AddressOf ControlAction

        AddHandler RemainingLifeTextBox.GotFocus, AddressOf ControlAction
        AddHandler RemainingLifeTextBox.KeyUp, AddressOf ControlKeyUp
        AddHandler RemainingLifeTextBox.Click, AddressOf ControlAction
        AddHandler RemainingLifeTextBox.DoubleClick, AddressOf ControlAction
        'AddHandler RemainingLifeTextBox.TextChanged, AddressOf ControlAction

        'AddHandler DepreciationMethodIDComboBox.GotFocus, AddressOf ControlAction
        AddHandler DepreciationMethodIDComboBox.SelectedIndexChanged, AddressOf ControlAction
        AddHandler DepreciationMethodIDSearchButton.Click, AddressOf ControlAction
        AddHandler DepreciationMethodIDEditButton.Click, AddressOf ControlAction
        AddHandler DatedDateTimePicker.GotFocus, AddressOf ControlAction

        AddHandler StartDateDateTimePicker.GotFocus, AddressOf ControlAction

        AddHandler EndDateDateTimePicker.GotFocus, AddressOf ControlAction

        'AddHandler DepreciationAccountIDComboBox.GotFocus, AddressOf ControlAction
        AddHandler DepreciationAccountIDComboBox.SelectedIndexChanged, AddressOf ControlAction
        AddHandler DepreciationAccountIDSearchButton.Click, AddressOf ControlAction
        AddHandler DepreciationAccountIDEditButton.Click, AddressOf ControlAction
        AddHandler DepreciationRateTextBox.GotFocus, AddressOf ControlAction
        AddHandler DepreciationRateTextBox.KeyUp, AddressOf ControlKeyUp
        AddHandler DepreciationRateTextBox.Click, AddressOf ControlAction
        AddHandler DepreciationRateTextBox.DoubleClick, AddressOf ControlAction
        'AddHandler DepreciationRateTextBox.TextChanged, AddressOf ControlAction

        AddHandler DepreciationExpenseTextBox.GotFocus, AddressOf ControlAction
        AddHandler DepreciationExpenseTextBox.KeyUp, AddressOf ControlKeyUp
        AddHandler DepreciationExpenseTextBox.Click, AddressOf ControlAction
        AddHandler DepreciationExpenseTextBox.DoubleClick, AddressOf ControlAction
        'AddHandler DepreciationExpenseTextBox.TextChanged, AddressOf ControlAction


    End Sub

    ''' <summary>
    ''' Handles Controls' GotFocus, Click, DoubleClick and TextChanged
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ControlAction(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim frm As Form = Nothing
        Dim recordID As Integer = 0

        If TypeOf (sender) Is TextBox Then

            If My.Computer.Clipboard.ContainsText Then
                PasteReset(True)
            End If

            If sender.SelectedText.Length > 0 Then
                CutCopyReset(True)
            Else
                CutCopyReset(False)
            End If

            If hasChanged < 1 Then
                If sender.Text <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

        ElseIf TypeOf (sender) Is ComboBox AndAlso openForm = False Then

            CutCopyReset(False)
            PasteReset(False)
            'check if action has effected any change in the Tag value
            If hasChanged < 1 Then
                If sender.SelectedValue <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

        ElseIf TypeOf (sender) Is Button Then

            'check if this is one of the editComboButtons





            'If sender Is Me.ItemIDEditButton Then

            '    recordID = Me.ItemIDComboBox.Tag

            '    Call OpenChildForm(ItemsDetail, "InEdit", recordID)
            '    ItemsDetail = Nothing
            '    'Call FillCombo(sender)

            'End If




        ElseIf TypeOf (sender) Is CheckBox Then

            CutCopyReset(False)
            PasteReset(False)

            If hasChanged < 1 Then
                If sender.Checked <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

            'this line is added for reporting purposes
            If sender.Checked = True Then sender.Text = "True" Else sender.Text = "False"

        ElseIf TypeOf (sender) Is RadioButton Then

            CutCopyReset(False)
            PasteReset(False)

            If hasChanged < 1 Then
                If sender.Checked <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

            'this line is added for reporting purposes
            If sender.Checked = True Then sender.Text = "True" Else sender.Text = "False"

        ElseIf TypeOf (sender) Is DateTimePicker Then

            sender.Format = DateTimePickerFormat.Long

            CutCopyReset(False)
            PasteReset(False)

            If hasChanged < 1 Then
                If sender.Value <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

        ElseIf TypeOf (sender) Is LinkLabel Then



        ElseIf TypeOf (sender) Is ListBox Then

            CutCopyReset(False)
            PasteReset(False)

            'If hasChanged < 1 Then
            '    If sender.Value <> sender.Tag Then
            '        isDirty = True
            '        hasChanged += 1
            '    Else
            '        isDirty = False
            '    End If
            'End If

        ElseIf TypeOf (sender) Is DataGridTextBox Then

        ElseIf TypeOf (sender) Is DataGridCell Then

        End If

        If hasChanged = 1 Then 'run this code only if it is the first time
            If isDirty Then
                SaveReset(True)
                Me.UndoTextButton.Enabled = True
                Me.UndoNavButton.Enabled = True
                'Me.RedoTextButton.Enabled = True
                'Me.RedoNavButton.Enabled = True
                PrintReset(True)
            Else
                SaveReset(False)
                Me.UndoTextButton.Enabled = False
                Me.UndoNavButton.Enabled = False
                'Me.RedoTextButton.Enabled = False
                'Me.RedoNavButton.Enabled = False
                PrintReset(False)
            End If
        End If

    End Sub
    ''' <summary>
    ''' Handles Controls' KeyUp events
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ControlKeyUp(ByVal sender As System.Object, ByVal e As KeyEventArgs)

        If TypeOf (sender) Is TextBox Then
            If sender.SelectedText.Length > 0 Then
                CutCopyReset(True)
            Else
                CutCopyReset(False)
            End If
            If hasChanged < 1 Then
                If sender.Text <> sender.Tag Then
                    isDirty = True
                Else
                    isDirty = False
                End If
            End If

        ElseIf TypeOf (sender) Is CheckBox Then
            If hasChanged < 1 Then
                If sender.Checked <> sender.Tag Then
                    isDirty = True
                Else
                    isDirty = False
                End If
            End If
        End If

        If hasChanged = 1 Then 'run this code only if it is the 
            If isDirty Then
                SaveReset(True)
                Me.UndoTextButton.Enabled = True
                Me.UndoNavButton.Enabled = True
            Else
                SaveReset(False)
                Me.UndoTextButton.Enabled = False
                Me.UndoNavButton.Enabled = False
                'Me.RedoTextButton.Enabled = False
                'Me.RedoNavButton.Enabled = False
            End If
        End If

    End Sub

    ''' <summary>
    ''' Removes form from SplitContainer.Panel1, FormsList and OpenEdits; triggered by any closing event
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemDepreciationDetail_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        frmClosing = True

    End Sub

    ''' <summary>
    ''' Check if any Control Values were changed
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function ChangesMade()

        isDirty = False

        For Each ctrl As System.Object In Me.mainSplitContainer.Panel1.Controls
            'Dim cTyp As Type = ctrl.GetType()
            If TypeOf (ctrl) Is TextBox Then
                If ctrl.Text <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is ComboBox Then
                If ctrl.SelectedIndex <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is CheckBox Then
                If ctrl.Checked <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is DateTimePicker Then
                If ctrl.Value <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is MonthCalendar Then
                If ctrl.Value <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is RadioButton Then
                If ctrl.Checked <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is PictureBox Then
                If ctrl.Text <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is RichTextBox Then
                If ctrl.Text <> ctrl.Tag Then isDirty = True
                'ElseIf TypeOf (ctrl) Is LinkLabel Then 'if any control in other containters, change the tag
                '    If ctrl.Text <> ctrl.Tag Then isDirty = True
                'ElseIf TypeOf (ctrl) Is DataGridView Then 'if any control in other containters, change the tag
                '    If ctrl.Text <> ctrl.Tag Then isDirty = True
                'ElseIf TypeOf (ctrl) Is ListView Then 'if any control in other containters, change the tag
                '    If ctrl.Text <> ctrl.Tag Then isDirty = True
                'ElseIf TypeOf (ctrl) Is ListBox Then 'if any control in other containters, change the tag
                '    If ctrl.Text <> ctrl.Tag Then isDirty = True
            End If
        Next

        Return isDirty

    End Function

#Region "MouseKeyEvents"

    ''' <summary>
    ''' KeyDown events for 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemDepreciationDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

       

    End Sub

    Private Sub ItemDepreciationDetail_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress

        If Asc(e.KeyChar) = Keys.Enter Then
            If TypeOf Me.ActiveControl Is TextBox Then
                Dim tb As TextBox = DirectCast(Me.ActiveControl, TextBox)
                If tb.Multiline = True And tb.AcceptsReturn = True Then
                    e.Handled = False
                Else
                    e.Handled = True
                    Dim frm As Form = Me.FindForm
                    frm.SelectNextControl(frm.ActiveControl, True, True, True, True)
                    frm.ActiveControl.Focus()
                End If
            End If
        End If

    End Sub

    Private Sub ItemDepreciationDetail_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyUp

        'note: there is a difference in handling KeyPress vs KeyDown/KeyUp
        If e.Control AndAlso e.KeyCode = Keys.A Then 'select all
        ElseIf e.Control AndAlso e.KeyCode = Keys.B Then 'bold
        ElseIf e.Control AndAlso e.KeyCode = Keys.X Then 'cut
        ElseIf e.Control AndAlso e.KeyCode = Keys.C Then 'copy
        ElseIf e.Control AndAlso e.KeyCode = Keys.V Then 'paste
        ElseIf e.Control AndAlso e.KeyCode = Keys.Z Then 'undo
        ElseIf e.Control AndAlso e.KeyCode = Keys.Insert Then 'copy selected
        ElseIf e.Control AndAlso e.KeyCode = Keys.Left Then 'move one word to left
        ElseIf e.Control AndAlso e.KeyCode = Keys.Down Then 'move to end of doc
        ElseIf e.Control AndAlso e.KeyCode = Keys.Up Then 'move to begining of doc
        ElseIf e.Control AndAlso e.KeyCode = Keys.Right Then 'move one word to right
            'MessageBox.Show("Ctrl + F")
            Exit Sub
        End If

        If e.Alt AndAlso e.KeyCode = Keys.F4 Then

            Me.Close()
            Exit Sub
        End If

        If e.Shift AndAlso e.KeyCode = Keys.D Then
            'MessageBox.Show("Delete")
            Exit Sub
        End If

        If e.KeyValue = Keys.F1 Then 'help
        ElseIf e.KeyValue = Keys.F2 Then
        ElseIf e.KeyValue = Keys.F3 Then 'search selected
        ElseIf e.KeyValue = Keys.F4 Then 'open find
        ElseIf e.KeyValue = Keys.F5 Then 'refresh
        ElseIf e.KeyValue = Keys.F6 Then
        ElseIf e.KeyValue = Keys.F7 Then
        ElseIf e.KeyValue = Keys.F8 Then
        ElseIf e.KeyValue = Keys.F9 Then
        ElseIf e.KeyValue = Keys.F10 Then 'save and close
        ElseIf e.KeyValue = Keys.F11 Then
        ElseIf e.KeyValue = Keys.F12 Then 'save and new
            ' code here to populate
            ' the default value

            'txtSearch.Focus()
            'SendKeys.Send("{End}")
            'MessageBox.Show("F3")
            Exit Sub
        End If

    End Sub

#End Region


#Region "PanelContextMenu"

    ''' <summary>
    ''' Calls PreviewProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PreviewPanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewPanelButton.Click

        Call PreviewProc()

    End Sub

    ''' <summary>
    ''' Calls pdfProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub pdfPanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pdfPanelButton.Click

        Call pdfProc()

    End Sub

    ''' <summary>
    ''' Calls EmailProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmailPanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailPanelButton.Click

        Call EmailProc()

    End Sub

    ''' <summary>
    ''' Calls PrintProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PrintPanelButtonItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintPanelButton.Click

        Call PrintProc()

    End Sub

    ''' <summary>
    ''' Calls ActivateProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ActivatePanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivatePanelButton.Click

        Call ActivateProc()

    End Sub

    ''' <summary>
    ''' Calls the forms reset procedure; sets form to original state
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ResetPanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetPanelButton.Click

        Call ResetForm()

    End Sub

#End Region

#Region "TextContextMenu"

    ''' <summary>
    ''' Calls the CutProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CutTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CutTextButton.Click

        Call CutProc()

    End Sub

    ''' <summary>
    ''' Calls the CopyProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CopyTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CopyTextButton.Click

        Call CopyProc()

    End Sub

    ''' <summary>
    ''' Calls the PasteProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PasteNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasteNavButton.Click

        Call PasteProc()

    End Sub

    ''' <summary>
    ''' Calls the UndoProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UndoNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UndoNavButton.Click

        Call UndoProc()

    End Sub

    ''' <summary>
    ''' Calls the RedoProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RedoNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RedoNavButton.Click

        Call UndoProc()

    End Sub

#End Region

#Region "NavigationButtons"

    ''' <summary>
    ''' Calls PreviewProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PreviewNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewNavButton.Click

        Call PreviewProc()

    End Sub

    ''' <summary>
    ''' Calls pdfProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub pdfNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pdfNavButton.Click

        Call pdfProc()

    End Sub

    ''' <summary>
    ''' Calls EmailProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmailNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailNavButton.Click

        Call EmailProc()

    End Sub

    ''' <summary>
    ''' Calls PrintProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PrintNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintNavButton.Click

        Call PrintProc()

    End Sub

    ''' <summary>
    ''' Calls CutProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CutNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CutNavButton.Click

        Call CutProc()

    End Sub

    ''' <summary>
    ''' Calls CopyProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CopyNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CopyNavButton.Click

        Call CopyProc()

    End Sub

    ''' <summary>
    ''' Calls PasteProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PasteTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasteTextButton.Click

        Call PasteProc()

    End Sub

    ''' <summary>
    ''' Calls UndoProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UndoTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UndoTextButton.Click

        Call UndoProc()

    End Sub

    ''' <summary>
    ''' Calls RedoProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RedoTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RedoTextButton.Click

        Call RedoProc()

    End Sub

    ''' <summary>
    ''' Deletes the currently open record; should move to the next record in the BindingSource
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DelNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelNavButton.Click

        'Dim myTable As String = String.Empty
        'For Each c As IComponent In Me.components.Components
        'If TypeOf (c) Is BindingSource Then
        'myTable = DirectCast(c, BindingSource).DataMember
        'Exit For
        'End If
        'Next
        'Call DeleteRecordSQL("ItemDepreciation", "DepreciationID = " & 0)
        'If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).DeselectAll()

        Call DeleteRecordSQL("ItemDepreciation", "DepreciationID = " & 0)

    End Sub

    ''' <summary>
    ''' Sends the path of the StageVideo to the MediaPlayer 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub VideoNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VideoNavButton.Click


    End Sub

    ''' <summary>
    ''' Calls Help for about the current form: ItemDepreciation
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub HelpNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HelpNavButton.Click

        'Dim Proc As New System.Diagnostics.Process
        'Proc.StartInfo.WorkingDirectory = Application.StartupPath
        ''Proc.StartInfo.WorkingDirectory = "C:\"
        'Proc.StartInfo.FileName = "\Helper.chm"
        'Proc.Start()

        'Shell("helper.chm", AppWinStyle.NormalFocus)

        HelpProvider.HelpNamespace = "CRUDHelp.chm"
        HelpProvider.SetHelpKeyword(Me, "leave")
        HelpProvider.SetHelpNavigator(Me, HelpNavigator.AssociateIndex)

    End Sub

#End Region

#Region "SideButtons"

    ''' <summary>
    ''' Calls the ItemDepreciationSave procedure which saves the record and closes this form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveCloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveCloseButton.Click

        Call SaveRecord("Close")

    End Sub

    ''' <summary>
    ''' Calls the ItemDepreciationSave procedure which saves the record and opens a new one
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveNewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveNewButton.Click


        Call SaveRecord("New")

    End Sub

    ''' <summary>
    ''' Checks if any value changed; Cancels the edit procedure and closes the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        If ChangesMade() = True Then
            Dim result As DialogResult
            result = MessageBox.Show("You have made changes to this record. " & _
            "Would you like to save your changes?" & vbLf & vbLf & _
            "Click Yes to save changes; Click No to close without saving", "Save Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            If result = Windows.Forms.DialogResult.Yes Then
                Call SaveRecord("Cancel")
            End If
        Else
            mainMDI.StatusLabel.Text = "No changes were made to the record"
        End If

        Me.Close()

    End Sub

    ''' <summary>
    ''' Resets the form to original state
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ResetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetButton.Click

        Call ResetForm()

    End Sub

#End Region
#Region "ControlChanges"

    ''' <summary>
    ''' Changes DateFormat and updates change made by user
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub LeaseStartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaseStartDateDateTimePicker.ValueChanged


        Me.LeaseStartDateDateTimePicker.Format = DateTimePickerFormat.Long
        hasChanged += 1

        SaveReset(True)
        PrintReset(True)

        Me.UndoNavButton.Enabled = True

    End Sub
    ''' <summary>
    ''' Changes DateFormat and updates change made by user
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub LeaseEndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaseEndDateDateTimePicker.ValueChanged


        Me.LeaseEndDateDateTimePicker.Format = DateTimePickerFormat.Long
        hasChanged += 1

        SaveReset(True)
        PrintReset(True)

        Me.UndoNavButton.Enabled = True

    End Sub
    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StartingBookValueTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartingBookValueTextBox.TextChanged

        If frmShown Then
            myPrec = 10
            myDec = 0

            Dim mLen As Integer = 0
            Dim dLen As Integer = 0

            If Me.StartingBookValueTextBox.Text.Contains(".") Then
                mLen = Me.StartingBookValueTextBox.Text.Trim.Substring(0, Me.StartingBookValueTextBox.Text.Trim.IndexOf(".")).Length
                If Me.StartingBookValueTextBox.Text.Trim.Substring(Me.StartingBookValueTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                    dLen = Me.StartingBookValueTextBox.Text.Trim.Substring(Me.StartingBookValueTextBox.Text.Trim.IndexOf(".") + 1).Length
                Else
                    dLen = 0
                    Me.StartingBookValueTextBox.Text = Me.StartingBookValueTextBox.Text.TrimEnd(".")
                End If
            Else
                mLen = Me.StartingBookValueTextBox.Text.Trim.Length
            End If

            If mLen > myPrec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If dLen > myDec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            Call ValidateMe(Me.StartingBookValueTextBox)
            Call ComputeDepreciation()

            If Me.StartingBookValueTextBox.Text.ToString.Trim() <> Me.StartingBookValueTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub

    Private Sub ComputeDepreciation()

        If String.IsNullOrEmpty(Me.StartingBookValueTextBox.Text) Then
            Exit Sub
        Else
            If Me.StartingBookValueTextBox.Text <= 0 Then
                Beep()
                mainMDI.StatusLabel.Text = "Starting Book Value should be > 0"
                Exit Sub
            End If
        End If
        StartingBookValue = Me.StartingBookValueTextBox.Text

        If String.IsNullOrEmpty(Me.AccumulatedDepreciationTextBox.Text) Then
            Exit Sub
        Else
            If Me.AccumulatedDepreciationTextBox.Text < 0 Then
                Beep()
                mainMDI.StatusLabel.Text = "Accumulated Depreciation should be 0 or more"
                Exit Sub
            End If
        End If
        AccumulatedDepreciation = Me.AccumulatedDepreciationTextBox.Text

        CurrentBookValue = StartingBookValue - AccumulatedDepreciation
        Me.CurrentBookValueTextBox.Text = CurrentBookValue

        If String.IsNullOrEmpty(Me.UsefulLifeTextBox.Text) Then
            'Beep()
            'mainMDI.StatusLabel.Text = "Useful Life Years should be > 0"
            Exit Sub
        Else
            If Me.UsefulLifeTextBox.Text <= 0 Then
                Beep()
                mainMDI.StatusLabel.Text = "Useful Life Years should be > 0"
                Exit Sub
            End If
        End If
        UsefulLife = Me.UsefulLifeTextBox.Text

        If String.IsNullOrEmpty(Me.SalvageValueTextBox.Text) Then
            Exit Sub
        Else
            If Me.SalvageValueTextBox.Text < 0 Then
                Beep()
                mainMDI.StatusLabel.Text = "Salvage Value should be 0 or more"
                Exit Sub
            End If
        End If
        SalvageValue = Me.SalvageValueTextBox.Text

        Select Case DepreciationMethodID

            Case 1 'StraightLine

                DepreciationExpense = (StartingBookValue - SalvageValue) / UsefulLife
                Me.DepreciationExpenseTextBox.Text = DepreciationExpense

            Case 2 ' Reducing Balance

                CurrentBookValue = Me.CurrentBookValueTextBox.Text

                If String.IsNullOrEmpty(Me.DepreciationRateTextBox.Text) Then
                    Exit Sub
                Else
                    If Me.DepreciationRateTextBox.Text < 0 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Depreciation Rate should be >= 0"
                        Exit Sub
                    End If
                End If
                DepreciationRate = Me.DepreciationRateTextBox.Text

                DepreciationExpense = (CurrentBookValue - SalvageValue) * (DepreciationRate / 100)
                Me.DepreciationExpenseTextBox.Text = DepreciationExpense

            Case 3 ' Units of Production

                If String.IsNullOrEmpty(Me.UsefulLifeUnitsTextBox.Text) Then
                    Exit Sub
                Else
                    If Me.UsefulLifeUnitsTextBox.Text < 0 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Useful life units value should be 0 or more"
                        Exit Sub
                    End If
                End If
                UsefulLifeUnits = Me.UsefulLifeUnitsTextBox.Text

                If String.IsNullOrEmpty(Me.RemainingLifeTextBox.Text) Then
                    Exit Sub
                Else
                    If Me.RemainingLifeTextBox.Text < 0 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Units produced/hours used value should be 0 or more"
                        Exit Sub
                    End If
                End If
                RemainingLife = Me.RemainingLifeTextBox.Text

                If RemainingLife = 0 Or UsefulLifeUnits = 0 Then
                    Me.DepreciationExpenseTextBox.Text = 0
                    DepreciationExpense = 0
                    Exit Sub
                End If
                DepreciationExpense = (RemainingLife / UsefulLifeUnits) * (StartingBookValue - SalvageValue)
                Me.DepreciationExpenseTextBox.Text = DepreciationExpense

            Case 4 ' Number of years units

                If String.IsNullOrEmpty(Me.RemainingLifeTextBox.Text) Then
                    Exit Sub
                Else
                    If Me.RemainingLifeTextBox.Text < 0 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Remaining Life value should be 0 or more"
                        Exit Sub
                    End If
                End If
                RemainingLife = Me.RemainingLifeTextBox.Text

                Dim SumOfDigits As Integer = 0
                For s As Integer = 1 To UsefulLife
                    SumOfDigits += s
                Next

                If RemainingLife >= SumOfDigits Then
                    Beep()
                    mainMDI.StatusLabel.Text = "Remaining Life of asset should not be more than its sum of digits (" & SumOfDigits & ")"
                    Exit Sub
                End If
                DepreciationExpense = (RemainingLife / SumOfDigits) * (StartingBookValue - SalvageValue)
                Me.DepreciationExpenseTextBox.Text = DepreciationExpense

        End Select

        'current book value
        If String.IsNullOrEmpty(Me.AccumulatedDepreciationTextBox.Text) Then
            Exit Sub
        Else
            If Me.AccumulatedDepreciationTextBox.Text <= 0 Then
                Exit Sub
            Else

                StartingBookValue = Me.StartingBookValueTextBox.Text
                AccumulatedDepreciation = Me.AccumulatedDepreciationTextBox.Text

                CurrentBookValue = StartingBookValue - AccumulatedDepreciation

            End If
        End If


    End Sub

    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AccumulatedDepreciationTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccumulatedDepreciationTextBox.TextChanged

        If frmShown Then
            myPrec = 18
            myDec = 2

            Dim mLen As Integer = 0
            Dim dLen As Integer = 0

            If Me.AccumulatedDepreciationTextBox.Text.Contains(".") Then
                mLen = Me.AccumulatedDepreciationTextBox.Text.Trim.Substring(0, Me.AccumulatedDepreciationTextBox.Text.Trim.IndexOf(".")).Length
                If Me.AccumulatedDepreciationTextBox.Text.Trim.Substring(Me.AccumulatedDepreciationTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                    dLen = Me.AccumulatedDepreciationTextBox.Text.Trim.Substring(Me.AccumulatedDepreciationTextBox.Text.Trim.IndexOf(".") + 1).Length
                Else
                    dLen = 0
                    Me.AccumulatedDepreciationTextBox.Text = Me.AccumulatedDepreciationTextBox.Text.TrimEnd(".")
                End If
            Else
                mLen = Me.AccumulatedDepreciationTextBox.Text.Trim.Length
            End If

            If mLen > myPrec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If dLen > myDec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            Call ValidateMe(Me.AccumulatedDepreciationTextBox)

            If Me.AccumulatedDepreciationTextBox.Text.ToString.Trim() <> Me.AccumulatedDepreciationTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

        Call ComputeDepreciation()

    End Sub

    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CurrentBookValueTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrentBookValueTextBox.TextChanged

        If frmShown Then
            myPrec = 18
            myDec = 2

            Dim mLen As Integer = 0
            Dim dLen As Integer = 0

            If Me.CurrentBookValueTextBox.Text.Contains(".") Then
                mLen = Me.CurrentBookValueTextBox.Text.Trim.Substring(0, Me.CurrentBookValueTextBox.Text.Trim.IndexOf(".")).Length
                If Me.CurrentBookValueTextBox.Text.Trim.Substring(Me.CurrentBookValueTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                    dLen = Me.CurrentBookValueTextBox.Text.Trim.Substring(Me.CurrentBookValueTextBox.Text.Trim.IndexOf(".") + 1).Length
                Else
                    dLen = 0
                    Me.CurrentBookValueTextBox.Text = Me.CurrentBookValueTextBox.Text.TrimEnd(".")
                End If
            Else
                mLen = Me.CurrentBookValueTextBox.Text.Trim.Length
            End If

            If mLen > myPrec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If dLen > myDec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            Call ValidateMe(Me.CurrentBookValueTextBox)

            If Me.CurrentBookValueTextBox.Text.ToString.Trim() <> Me.CurrentBookValueTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub

    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UsefulLifeTextBox.TextChanged

        If frmShown Then
            myPrec = 10
            myDec = 2

            Dim mLen As Integer = 0
            Dim dLen As Integer = 0

            If Me.UsefulLifeTextBox.Text.Contains(".") Then
                mLen = Me.UsefulLifeTextBox.Text.Trim.Substring(0, Me.UsefulLifeTextBox.Text.Trim.IndexOf(".")).Length
                If Me.UsefulLifeTextBox.Text.Trim.Substring(Me.UsefulLifeTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                    dLen = Me.UsefulLifeTextBox.Text.Trim.Substring(Me.UsefulLifeTextBox.Text.Trim.IndexOf(".") + 1).Length
                Else
                    dLen = 0
                    Me.UsefulLifeTextBox.Text = Me.UsefulLifeTextBox.Text.TrimEnd(".")
                End If
            Else
                mLen = Me.UsefulLifeTextBox.Text.Trim.Length
            End If

            If mLen > myPrec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If dLen > myDec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            Call ValidateMe(Me.UsefulLifeTextBox)
            Call ComputeDepreciation()

            If Me.UsefulLifeTextBox.Text.ToString.Trim() <> Me.UsefulLifeTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub

    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalvageValueTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalvageValueTextBox.TextChanged

        If frmShown Then
            myPrec = 10
            myDec = 2

            Dim mLen As Integer = 0
            Dim dLen As Integer = 0

            If Me.SalvageValueTextBox.Text.Contains(".") Then
                mLen = Me.SalvageValueTextBox.Text.Trim.Substring(0, Me.SalvageValueTextBox.Text.Trim.IndexOf(".")).Length
                If Me.SalvageValueTextBox.Text.Trim.Substring(Me.SalvageValueTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                    dLen = Me.SalvageValueTextBox.Text.Trim.Substring(Me.SalvageValueTextBox.Text.Trim.IndexOf(".") + 1).Length
                Else
                    dLen = 0
                    Me.SalvageValueTextBox.Text = Me.SalvageValueTextBox.Text.TrimEnd(".")
                End If
            Else
                mLen = Me.SalvageValueTextBox.Text.Trim.Length
            End If

            If mLen > myPrec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If dLen > myDec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            Call ValidateMe(Me.SalvageValueTextBox)
            Call ComputeDepreciation()

            If Me.SalvageValueTextBox.Text.ToString.Trim() <> Me.SalvageValueTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub

    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeUnitsTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UsefulLifeUnitsTextBox.TextChanged

        If frmShown Then
            myPrec = 10
            myDec = 2

            Dim mLen As Integer = 0
            Dim dLen As Integer = 0

            If Me.UsefulLifeUnitsTextBox.Text.Contains(".") Then
                mLen = Me.UsefulLifeUnitsTextBox.Text.Trim.Substring(0, Me.UsefulLifeUnitsTextBox.Text.Trim.IndexOf(".")).Length
                If Me.UsefulLifeUnitsTextBox.Text.Trim.Substring(Me.UsefulLifeUnitsTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                    dLen = Me.UsefulLifeUnitsTextBox.Text.Trim.Substring(Me.UsefulLifeUnitsTextBox.Text.Trim.IndexOf(".") + 1).Length
                Else
                    dLen = 0
                    Me.UsefulLifeUnitsTextBox.Text = Me.UsefulLifeUnitsTextBox.Text.TrimEnd(".")
                End If
            Else
                mLen = Me.UsefulLifeUnitsTextBox.Text.Trim.Length
            End If

            If mLen > myPrec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If dLen > myDec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            Call ValidateMe(Me.UsefulLifeUnitsTextBox)
            Call ComputeDepreciation()

            If Me.UsefulLifeUnitsTextBox.Text.ToString.Trim() <> Me.UsefulLifeUnitsTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub

    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RemainingLifeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RemainingLifeTextBox.TextChanged

        If frmShown Then
            myPrec = 10
            myDec = 2

            Dim mLen As Integer = 0
            Dim dLen As Integer = 0

            If Me.RemainingLifeTextBox.Text.Contains(".") Then
                mLen = Me.RemainingLifeTextBox.Text.Trim.Substring(0, Me.RemainingLifeTextBox.Text.Trim.IndexOf(".")).Length
                If Me.RemainingLifeTextBox.Text.Trim.Substring(Me.RemainingLifeTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                    dLen = Me.RemainingLifeTextBox.Text.Trim.Substring(Me.RemainingLifeTextBox.Text.Trim.IndexOf(".") + 1).Length
                Else
                    dLen = 0
                    Me.RemainingLifeTextBox.Text = Me.RemainingLifeTextBox.Text.TrimEnd(".")
                End If
            Else
                mLen = Me.RemainingLifeTextBox.Text.Trim.Length
            End If

            If mLen > myPrec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If dLen > myDec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            Call ValidateMe(Me.RemainingLifeTextBox)
            Call ComputeDepreciation()

            If Me.RemainingLifeTextBox.Text.ToString.Trim() <> Me.RemainingLifeTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub

    ''' <summary>
    ''' Changes DateFormat and updates change made by user
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DatedDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatedDateTimePicker.ValueChanged


        Me.DatedDateTimePicker.Format = DateTimePickerFormat.Long
        hasChanged += 1

        SaveReset(True)
        PrintReset(True)

        Me.UndoNavButton.Enabled = True

    End Sub
    ''' <summary>
    ''' Changes DateFormat and updates change made by user
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged

        If Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then
            MsgBox("End Date must be greater than start date" & vbLf & _
                   "Please re-enter", MsgBoxStyle.OkOnly)
            Me.StartDateDateTimePicker.Focus()
            Exit Sub
        End If


        Me.StartDateDateTimePicker.Format = DateTimePickerFormat.Long
        hasChanged += 1

        SaveReset(True)
        PrintReset(True)

        Me.UndoNavButton.Enabled = True

    End Sub
    ''' <summary>
    ''' Changes DateFormat and updates change made by user
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

        If Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then
            MsgBox("End Date must be greater than start date" & vbLf & _
                   "Please re-enter", MsgBoxStyle.OkOnly)
            Me.EndDateDateTimePicker.Focus()
            Exit Sub
        End If


        Me.EndDateDateTimePicker.Format = DateTimePickerFormat.Long
        hasChanged += 1

        SaveReset(True)
        PrintReset(True)

        Me.UndoNavButton.Enabled = True

    End Sub
    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationRateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepreciationRateTextBox.TextChanged

        If frmShown Then
            myPrec = 18
            myDec = 2

            Dim mLen As Integer = 0
            Dim dLen As Integer = 0

            If Me.DepreciationRateTextBox.Text.Contains(".") Then
                mLen = Me.DepreciationRateTextBox.Text.Trim.Substring(0, Me.DepreciationRateTextBox.Text.Trim.IndexOf(".")).Length
                If Me.DepreciationRateTextBox.Text.Trim.Substring(Me.DepreciationRateTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                    dLen = Me.DepreciationRateTextBox.Text.Trim.Substring(Me.DepreciationRateTextBox.Text.Trim.IndexOf(".") + 1).Length
                Else
                    dLen = 0
                    Me.DepreciationRateTextBox.Text = Me.DepreciationRateTextBox.Text.TrimEnd(".")
                End If
            Else
                mLen = Me.DepreciationRateTextBox.Text.Trim.Length
            End If

            If mLen > myPrec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If dLen > myDec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If CDec(Me.DepreciationRateTextBox.Text) > 100 Then
                Beep()
                mainMDI.StatusLabel.Text = "Depreciation rate cannot be more than 100%"
                Me.DepreciationRateTextBox.Text = 0
                Exit Sub
            End If

            Call ValidateMe(Me.DepreciationRateTextBox)
            Call ComputeDepreciation()

            If Me.DepreciationRateTextBox.Text.ToString.Trim() <> Me.DepreciationRateTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub

    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationExpenseTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepreciationExpenseTextBox.TextChanged

        If frmShown Then
            myPrec = 18
            myDec = 2

            Dim mLen As Integer = 0
            Dim dLen As Integer = 0

            If Me.DepreciationExpenseTextBox.Text.Contains(".") Then
                mLen = Me.DepreciationExpenseTextBox.Text.Trim.Substring(0, Me.DepreciationExpenseTextBox.Text.Trim.IndexOf(".")).Length
                If Me.DepreciationExpenseTextBox.Text.Trim.Substring(Me.DepreciationExpenseTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                    dLen = Me.DepreciationExpenseTextBox.Text.Trim.Substring(Me.DepreciationExpenseTextBox.Text.Trim.IndexOf(".") + 1).Length
                Else
                    dLen = 0
                    Me.DepreciationExpenseTextBox.Text = Me.DepreciationExpenseTextBox.Text.TrimEnd(".")
                End If
            Else
                mLen = Me.DepreciationExpenseTextBox.Text.Trim.Length
            End If

            If mLen > myPrec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If dLen > myDec Then
                MessageBox.Show("The figure you entered is larger than permissible" & vbLf & vbLf & _
                "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            Call ValidateMe(Me.DepreciationExpenseTextBox)

            If Me.DepreciationExpenseTextBox.Text.ToString.Trim() <> Me.DepreciationExpenseTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub


#End Region

#Region "ControlKeyUp"


    ''' <summary>
    ''' Changes SelectedIndex and Opens Option to create new Items if required
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemIDComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles ItemIDComboBox.SelectedIndexChanged

        If Not frmShown Or frmClosing Then Exit Sub
        If Me.ItemIDComboBox.SelectedIndex > -1 Then

            isDirty = True
            hasChanged += 1

            Me.ItemIDEditButton.Enabled = True

            SaveReset(True)
            PrintReset(True)

            Me.RedoNavButton.Enabled = True

            If Me.ItemIDComboBox.SelectedIndex = Me.ItemIDComboBox.Items.Count - 1 AndAlso Me.ItemIDComboBox.Text.StartsWith("- Add New") Then

                If _isImport Then
                    Me.ItemIDComboBox.SelectedIndex = -1
                    Exit Sub
                End If

             

            End If

            ItemID = fc.SelectedID(Me.ItemIDComboBox)

            DepreciationExpenseTextBox.Text = 0
        End If

    End Sub

    ''' <summary>
    ''' Call Search Form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemIDSearchButton_Click(sender As System.Object, e As System.EventArgs) Handles ItemIDSearchButton.Click

        

    End Sub

    ''' <summary>
    ''' Opens ItemsForm to edit the currently selected Items
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemIDEditButton_Click(sender As System.Object, e As System.EventArgs) Handles ItemIDEditButton.Click

        ItemID = fc.SelectedID(Me.ItemIDComboBox)
       

    End Sub

    ''' <summary>
    ''' Fires up the Search function
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemIDComboBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ItemIDComboBox.KeyUp

   

    End Sub

    ''' <summary>
    ''' Validates if user typed none existent value
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemIDComboBox_Leave(sender As Object, e As System.EventArgs) Handles ItemIDComboBox.Leave

        If Me.ItemIDComboBox.Items.Contains(Me.ItemIDComboBox.Text) Then
            Beep()
            Dim frm As DialogResult = MessageBox.Show("Sorry the value does not exist", "New Value", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
            If frm = Windows.Forms.DialogResult.Yes Then
                MsgBox("A new item form will be open")
            Else
                Me.ItemIDComboBox.Focus()
            End If
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StartingBookValueTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles StartingBookValueTextBox.KeyUp

        If Me.StartingBookValueTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AccumulatedDepreciationTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles AccumulatedDepreciationTextBox.KeyUp

        If Me.AccumulatedDepreciationTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CurrentBookValueTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CurrentBookValueTextBox.KeyUp

        If Me.CurrentBookValueTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles UsefulLifeTextBox.KeyUp

        If Me.UsefulLifeTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalvageValueTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles SalvageValueTextBox.KeyUp

        If Me.SalvageValueTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeUnitsTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles UsefulLifeUnitsTextBox.KeyUp

        If Me.UsefulLifeUnitsTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RemainingLifeTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles RemainingLifeTextBox.KeyUp

        If Me.RemainingLifeTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub


    ''' <summary>
    ''' Changes SelectedIndex and Opens Option to create new ItemDepreciationMethod if required
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationMethodIDComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles DepreciationMethodIDComboBox.SelectedIndexChanged

        If Not frmShown Or frmClosing Then Exit Sub
        UsefulLifePanel.Visible = True
        RemainingLifePanel.Visible = True
        DepreciationRatePanel.Visible = True
        RemainingLifeLabel.Text = "Remaining Life"
        If Me.DepreciationMethodIDComboBox.SelectedIndex > -1 Then

            isDirty = True
            hasChanged += 1

            Me.DepreciationMethodIDEditButton.Enabled = True

            SaveReset(True)
            PrintReset(True)

            Me.RedoNavButton.Enabled = True

            If Me.DepreciationMethodIDComboBox.SelectedIndex = Me.DepreciationMethodIDComboBox.Items.Count - 1 AndAlso Me.DepreciationMethodIDComboBox.Text.StartsWith("- Add New") Then

                If _isImport Then
                    Me.DepreciationMethodIDComboBox.SelectedIndex = -1
                    Exit Sub
                End If

               

            End If

            DepreciationMethodID = fc.SelectedID(Me.DepreciationMethodIDComboBox)
            If DepreciationMethodID = 1 Then
                AccumulatedDepreciationTextBox.ReadOnly = True
                AccumulatedDepreciationTextBox.ForeColor = Color.Blue
                Me.UsefulLifeUnitsPanel.Visible = False
                DepreciationRatePanel.Visible = False
                RemainingLifePanel.Visible = False
                UsefulLifeUnitsTextBox.Text = 0
                DepreciationRateTextBox.Text = 0
                RemainingLifeTextBox.Text = 0
            ElseIf DepreciationMethodID = 2 Then
                UsefulLifeUnitsPanel.Visible = False
                UsefulLifeUnitsTextBox.Text = 0
                ' DepreciationRatePanel.Visible = True
            ElseIf DepreciationMethodID = 3 Then
                UsefulLifePanel.Visible = False
                'RemainingLifePanel.Visible = True
                RemainingLifeLabel.Text = "Units Consumed"
                DepreciationRatePanel.Visible = False
                UsefulLifeUnitsTextBox.Text = 0
                DepreciationRateTextBox.Text = 0
            ElseIf DepreciationMethodID = 4 Then
                UsefulLifeUnitsPanel.Visible = False
                'RemainingLifePanel.Visible = False
                DepreciationRatePanel.Visible = False
                UsefulLifeUnitsTextBox.Text = 0
                DepreciationRateTextBox.Text = 0
            End If
            Call ComputeDepreciation()

        End If

    End Sub

    ''' <summary>
    ''' Call Search Form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationMethodIDSearchButton_Click(sender As System.Object, e As System.EventArgs) Handles DepreciationMethodIDSearchButton.Click

        If DepreciationMethodIDComboBox.Items.Count > 1 Then
            '  DepreciationMethodID = SearchRecord("ItemDepreciationMethod", {"DepreciationMethodID", "DepreciationMethod", "Description", "myGuid"}, "DepreciationMethod")
            If DepreciationMethodID > 0 Then
                fc.FillCombo(Me.DepreciationMethodIDComboBox, "ItemDepreciationMethod", "DepreciationMethodID", DepreciationMethodID, "DepreciationMethod")
            End If
        Else
            Console.Beep()
            mainMDI.StatusLabel.ForeColor = Color.Red
            mainMDI.StatusLabel.Text = "No items to search"
        End If

    End Sub

    ''' <summary>
    ''' Opens ItemDepreciationMethodForm to edit the currently selected ItemDepreciationMethod
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationMethodIDEditButton_Click(sender As System.Object, e As System.EventArgs) Handles DepreciationMethodIDEditButton.Click

        DepreciationMethodID = fc.SelectedID(Me.DepreciationMethodIDComboBox)
      

    End Sub

    ''' <summary>
    ''' Fires up the Search function
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationMethodIDComboBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DepreciationMethodIDComboBox.KeyUp

        If e.KeyCode = Keys.F3 Then
            If sender.Items.Count > 1 Then
                ' DepreciationMethodID = SearchRecord("ItemDepreciationMethod", {"DepreciationMethodID", "DepreciationMethod", "Description", "myGuid"}, "DepreciationMethod")
                If DepreciationMethodID > 0 Then
                    Call FillComboBoxes(Me.DepreciationMethodIDComboBox)
                End If
            Else
                Console.Beep()
                mainMDI.StatusLabel.ForeColor = Color.Red
                mainMDI.StatusLabel.Text = "No items to search"
            End If
        End If

    End Sub

    ''' <summary>
    ''' Validates if user typed none existent value
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationMethodIDComboBox_Leave(sender As Object, e As System.EventArgs) Handles DepreciationMethodIDComboBox.Leave

        If Me.DepreciationMethodIDComboBox.Items.Contains(Me.DepreciationMethodIDComboBox.Text) Then
            Beep()
            Dim frm As DialogResult = MessageBox.Show("Sorry the value does not exist", "New Value", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
            If frm = Windows.Forms.DialogResult.Yes Then
                MsgBox("A new item form will be open")
            Else
                Me.DepreciationMethodIDComboBox.Focus()
            End If
        End If

    End Sub

    Dim ItemName As String = String.Empty

    ''' <summary>
    ''' Changes SelectedIndex and Opens Option to create new Account if required
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationAccountIDComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles DepreciationAccountIDComboBox.SelectedIndexChanged

        If Not frmShown Or frmClosing Then Exit Sub

        If Me.DepreciationAccountIDComboBox.SelectedIndex > -1 Then

            isDirty = True
            hasChanged += 1

            Me.DepreciationAccountIDEditButton.Enabled = True

            SaveReset(True)
            PrintReset(True)

            Me.RedoNavButton.Enabled = True

            If Me.DepreciationAccountIDComboBox.SelectedIndex = Me.DepreciationAccountIDComboBox.Items.Count - 1 AndAlso Me.DepreciationAccountIDComboBox.Text.StartsWith("- Add New") Then

                If _isImport Then
                    Me.DepreciationAccountIDComboBox.SelectedIndex = -1
                    Exit Sub
                End If


            End If

            DepreciationAccountID = fc.SelectedID(Me.DepreciationAccountIDComboBox)

        End If

    End Sub

    ''' <summary>
    ''' Call Search Form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationAccountIDSearchButton_Click(sender As System.Object, e As System.EventArgs) Handles DepreciationAccountIDSearchButton.Click

        'If DepreciationAccountIDComboBox.Items.Count > 1 Then
        '    DepreciationAccountID = SearchRecord("Account", {"AccountID", "Account", "AccountNo", "Description", "ReserveName", "BankAcNo", "Bank", "Notes"}, "Account")
        '    If DepreciationAccountID > 0 Then
        '        fc.FillCombo(Me.DepreciationAccountIDComboBox, "Account", "AccountID", DepreciationAccountID, "Account")
        '    End If
        'Else
        '    Console.Beep()
        '    mainMDI.StatusLabel.ForeColor = Color.Red
        '    mainMDI.StatusLabel.Text = "No items to search"
        'End If

    End Sub

    ''' <summary>
    ''' Opens AccountForm to edit the currently selected Account
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationAccountIDEditButton_Click(sender As System.Object, e As System.EventArgs) Handles DepreciationAccountIDEditButton.Click

        DepreciationAccountID = fc.SelectedID(Me.DepreciationAccountIDComboBox)
       

    End Sub

    ''' <summary>
    ''' Fires up the Search function
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationAccountIDComboBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DepreciationAccountIDComboBox.KeyUp

     

    End Sub

    ''' <summary>
    ''' Validates if user typed none existent value
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationAccountIDComboBox_Leave(sender As Object, e As System.EventArgs) Handles DepreciationAccountIDComboBox.Leave

        If Me.DepreciationAccountIDComboBox.Items.Contains(Me.DepreciationAccountIDComboBox.Text) Then
            Beep()
            Dim frm As DialogResult = MessageBox.Show("Sorry the value does not exist", "New Value", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
            If frm = Windows.Forms.DialogResult.Yes Then
                MsgBox("A new item form will be open")
            Else
                Me.DepreciationAccountIDComboBox.Focus()
            End If
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationRateTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DepreciationRateTextBox.KeyUp

        If Me.DepreciationRateTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationExpenseTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DepreciationExpenseTextBox.KeyUp

        If Me.DepreciationExpenseTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub


#End Region

#Region "ControlMouseClick"

    ''' <summary>
    ''' Set the focus on the ComboBox and pulls down the DropDown 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemIDComboBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ItemIDComboBox.MouseClick

        'Me.ItemIDComboBox.Focus()
        'Me.ItemIDComboBox.DroppedDown = True

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StartingBookValueTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles StartingBookValueTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.StartingBookValueTextBox.SelectionStart
        Me.StartingBookValueTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.StartingBookValueTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.StartingBookValueTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.StartingBookValueTextBox.SelectionStart = newPos
                Me.StartingBookValueTextBox.SelectionLength = oldPos - newPos
            Else
                Me.StartingBookValueTextBox.SelectionStart = oldPos
                Me.StartingBookValueTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AccumulatedDepreciationTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles AccumulatedDepreciationTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.AccumulatedDepreciationTextBox.SelectionStart
        Me.AccumulatedDepreciationTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.AccumulatedDepreciationTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.AccumulatedDepreciationTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.AccumulatedDepreciationTextBox.SelectionStart = newPos
                Me.AccumulatedDepreciationTextBox.SelectionLength = oldPos - newPos
            Else
                Me.AccumulatedDepreciationTextBox.SelectionStart = oldPos
                Me.AccumulatedDepreciationTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CurrentBookValueTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CurrentBookValueTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.CurrentBookValueTextBox.SelectionStart
        Me.CurrentBookValueTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.CurrentBookValueTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.CurrentBookValueTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.CurrentBookValueTextBox.SelectionStart = newPos
                Me.CurrentBookValueTextBox.SelectionLength = oldPos - newPos
            Else
                Me.CurrentBookValueTextBox.SelectionStart = oldPos
                Me.CurrentBookValueTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles UsefulLifeTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.UsefulLifeTextBox.SelectionStart
        Me.UsefulLifeTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.UsefulLifeTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.UsefulLifeTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.UsefulLifeTextBox.SelectionStart = newPos
                Me.UsefulLifeTextBox.SelectionLength = oldPos - newPos
            Else
                Me.UsefulLifeTextBox.SelectionStart = oldPos
                Me.UsefulLifeTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalvageValueTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles SalvageValueTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.SalvageValueTextBox.SelectionStart
        Me.SalvageValueTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.SalvageValueTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.SalvageValueTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.SalvageValueTextBox.SelectionStart = newPos
                Me.SalvageValueTextBox.SelectionLength = oldPos - newPos
            Else
                Me.SalvageValueTextBox.SelectionStart = oldPos
                Me.SalvageValueTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeUnitsTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles UsefulLifeUnitsTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.UsefulLifeUnitsTextBox.SelectionStart
        Me.UsefulLifeUnitsTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.UsefulLifeUnitsTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.UsefulLifeUnitsTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.UsefulLifeUnitsTextBox.SelectionStart = newPos
                Me.UsefulLifeUnitsTextBox.SelectionLength = oldPos - newPos
            Else
                Me.UsefulLifeUnitsTextBox.SelectionStart = oldPos
                Me.UsefulLifeUnitsTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RemainingLifeTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles RemainingLifeTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.RemainingLifeTextBox.SelectionStart
        Me.RemainingLifeTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.RemainingLifeTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.RemainingLifeTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.RemainingLifeTextBox.SelectionStart = newPos
                Me.RemainingLifeTextBox.SelectionLength = oldPos - newPos
            Else
                Me.RemainingLifeTextBox.SelectionStart = oldPos
                Me.RemainingLifeTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Set the focus on the ComboBox and pulls down the DropDown 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationMethodIDComboBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DepreciationMethodIDComboBox.MouseClick

        'Me.DepreciationMethodIDComboBox.Focus()
        'Me.DepreciationMethodIDComboBox.DroppedDown = True

    End Sub

    ''' <summary>
    ''' Set the focus on the ComboBox and pulls down the DropDown 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationAccountIDComboBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DepreciationAccountIDComboBox.MouseClick

        'Me.DepreciationAccountIDComboBox.Focus()
        'Me.DepreciationAccountIDComboBox.DroppedDown = True

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationRateTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DepreciationRateTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.DepreciationRateTextBox.SelectionStart
        Me.DepreciationRateTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.DepreciationRateTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.DepreciationRateTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.DepreciationRateTextBox.SelectionStart = newPos
                Me.DepreciationRateTextBox.SelectionLength = oldPos - newPos
            Else
                Me.DepreciationRateTextBox.SelectionStart = oldPos
                Me.DepreciationRateTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationExpenseTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DepreciationExpenseTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.DepreciationExpenseTextBox.SelectionStart
        Me.DepreciationExpenseTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.DepreciationExpenseTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.DepreciationExpenseTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.DepreciationExpenseTextBox.SelectionStart = newPos
                Me.DepreciationExpenseTextBox.SelectionLength = oldPos - newPos
            Else
                Me.DepreciationExpenseTextBox.SelectionStart = oldPos
                Me.DepreciationExpenseTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub


#End Region

#Region "ControlMouseDoubleClick"

    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StartingBookValueTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles StartingBookValueTextBox.MouseDoubleClick

        If Me.StartingBookValueTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AccumulatedDepreciationTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles AccumulatedDepreciationTextBox.MouseDoubleClick

        If Me.AccumulatedDepreciationTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CurrentBookValueTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CurrentBookValueTextBox.MouseDoubleClick

        If Me.CurrentBookValueTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles UsefulLifeTextBox.MouseDoubleClick

        If Me.UsefulLifeTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalvageValueTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles SalvageValueTextBox.MouseDoubleClick

        If Me.SalvageValueTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeUnitsTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles UsefulLifeUnitsTextBox.MouseDoubleClick

        If Me.UsefulLifeUnitsTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RemainingLifeTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles RemainingLifeTextBox.MouseDoubleClick

        If Me.RemainingLifeTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationRateTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DepreciationRateTextBox.MouseDoubleClick

        If Me.DepreciationRateTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationExpenseTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DepreciationExpenseTextBox.MouseDoubleClick

        If Me.DepreciationExpenseTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

#End Region

#Region "ControlGotFocus"

    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StartingBookValueTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles StartingBookValueTextBox.GotFocus

        If Me.StartingBookValueTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AccumulatedDepreciationTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles AccumulatedDepreciationTextBox.GotFocus

        If Me.AccumulatedDepreciationTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CurrentBookValueTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles CurrentBookValueTextBox.GotFocus

        If Me.CurrentBookValueTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles UsefulLifeTextBox.GotFocus

        If Me.UsefulLifeTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalvageValueTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles SalvageValueTextBox.GotFocus

        If Me.SalvageValueTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeUnitsTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles UsefulLifeUnitsTextBox.GotFocus

        If Me.UsefulLifeUnitsTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RemainingLifeTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles RemainingLifeTextBox.GotFocus

        If Me.RemainingLifeTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationRateTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DepreciationRateTextBox.GotFocus

        If Me.DepreciationRateTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationExpenseTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DepreciationExpenseTextBox.GotFocus

        If Me.DepreciationExpenseTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub

#End Region

#Region "ControlLeave"

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StartingBookValueTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles StartingBookValueTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)
        FormatMe(Me.StartingBookValueTextBox)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AccumulatedDepreciationTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AccumulatedDepreciationTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)
        FormatMe(Me.AccumulatedDepreciationTextBox)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CurrentBookValueTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles CurrentBookValueTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)
        FormatMe(Me.CurrentBookValueTextBox)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles UsefulLifeTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)
        FormatMe(Me.UsefulLifeTextBox)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalvageValueTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles SalvageValueTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)
        FormatMe(Me.SalvageValueTextBox)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsefulLifeUnitsTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles UsefulLifeUnitsTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)
        FormatMe(Me.UsefulLifeUnitsTextBox)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RemainingLifeTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles RemainingLifeTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)
        FormatMe(Me.RemainingLifeTextBox)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationRateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DepreciationRateTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)
        FormatMe(Me.DepreciationRateTextBox)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DepreciationExpenseTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DepreciationExpenseTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)
        FormatMe(Me.DepreciationExpenseTextBox)

    End Sub


#End Region

#Region "ControlValidating"


#End Region


    ''' <summary>
    ''' Calls the Record Save procedure from the Module
    ''' </summary>
    ''' <remarks></remarks>
    Private Function AssignItemDepreciationValues() As Boolean
        If Me.ItemIDComboBox.SelectedIndex > -1 Then
            ItemID = fc.SelectedID(Me.ItemIDComboBox)
        ElseIf _isImport AndAlso Not (isFKV AndAlso Me.ItemIDComboBox.Tag Is Nothing) Then
            ItemID = Me.ItemIDComboBox.Tag 'Introduced for Data Importation
        Else
            Media.SystemSounds.Asterisk.Play()
            mainMDI.StatusLabel.ForeColor = Color.Red
            mainMDI.StatusLabel.Text = "Item is required"
            Me.ItemIDComboBox.Focus()
            Return False
        End If
        isLeased = Me.isLeasedCheckBox.Checked
        LeaseStartDate = Me.LeaseStartDateDateTimePicker.Value
        LeaseEndDate = Me.LeaseEndDateDateTimePicker.Value
        If String.IsNullOrEmpty(Me.StartingBookValueTextBox.Text) Then StartingBookValue = 0 Else StartingBookValue = Me.StartingBookValueTextBox.Text
        If String.IsNullOrEmpty(Me.AccumulatedDepreciationTextBox.Text) Then AccumulatedDepreciation = 0 Else AccumulatedDepreciation = Me.AccumulatedDepreciationTextBox.Text
        If String.IsNullOrEmpty(Me.CurrentBookValueTextBox.Text) Then CurrentBookValue = 0 Else CurrentBookValue = Me.CurrentBookValueTextBox.Text
        If String.IsNullOrEmpty(Me.UsefulLifeTextBox.Text) Then UsefulLife = 0 Else UsefulLife = Me.UsefulLifeTextBox.Text
        If String.IsNullOrEmpty(Me.SalvageValueTextBox.Text) Then SalvageValue = 0 Else SalvageValue = Me.SalvageValueTextBox.Text
        If String.IsNullOrEmpty(Me.UsefulLifeUnitsTextBox.Text) Then UsefulLifeUnits = 0 Else UsefulLifeUnits = Me.UsefulLifeUnitsTextBox.Text
        If String.IsNullOrEmpty(Me.RemainingLifeTextBox.Text) Then RemainingLife = 0 Else RemainingLife = Me.RemainingLifeTextBox.Text
        If Me.DepreciationMethodIDComboBox.SelectedIndex > -1 Then
            DepreciationMethodID = fc.SelectedID(Me.DepreciationMethodIDComboBox)
        ElseIf _isImport AndAlso Not (isFKV AndAlso Me.DepreciationMethodIDComboBox.Tag Is Nothing) Then
            DepreciationMethodID = Me.DepreciationMethodIDComboBox.Tag 'Introduced for Data Importation
        Else
            Media.SystemSounds.Asterisk.Play()
            mainMDI.StatusLabel.ForeColor = Color.Red
            mainMDI.StatusLabel.Text = "Depreciation Method is required"
            Me.DepreciationMethodIDComboBox.Focus()
            Return False
        End If
        Dated = Me.DatedDateTimePicker.Value
        StartDate = Me.StartDateDateTimePicker.Value
        EndDate = Me.EndDateDateTimePicker.Value
        If Me.DepreciationAccountIDComboBox.SelectedIndex > -1 Then
            DepreciationAccountID = fc.SelectedID(Me.DepreciationAccountIDComboBox)
            ItemName = Me.DepreciationAccountIDComboBox.Text
        ElseIf _isImport AndAlso Not (isFKV AndAlso Me.DepreciationAccountIDComboBox.Tag Is Nothing) Then
            DepreciationAccountID = Me.DepreciationAccountIDComboBox.Tag 'Introduced for Data Importation
            ItemName = Me.DepreciationAccountIDComboBox.Text
        Else
            Media.SystemSounds.Asterisk.Play()
            mainMDI.StatusLabel.ForeColor = Color.Red
            mainMDI.StatusLabel.Text = "Depreciation Account is required"
            Me.DepreciationAccountIDComboBox.Focus()
            Return False
        End If
        If String.IsNullOrEmpty(Me.DepreciationRateTextBox.Text) Then DepreciationRate = 0 Else DepreciationRate = Me.DepreciationRateTextBox.Text
        If String.IsNullOrEmpty(Me.DepreciationExpenseTextBox.Text) Then DepreciationExpense = 0 Else DepreciationExpense = Me.DepreciationExpenseTextBox.Text


        Return True

    End Function
    Private Sub SaveDepreciationJournal()   'Create Service Fee Journal


        'PreparedByID = myUserID
        'ApprovedByID = myUserID
        'AuthorisedByID = myUserID

        ''Dr Customer Deposts Escrow
        'JournalID = ServiceFeeWJID
        'JournalBSID  = 0
        'myGuid  = String.Empty
        'Dated As DateTime 
        'JournalID  = 0
        Quan = 1
        Rate = CDec(DepreciationExpenseTextBox.Text)
        Dated = AppDate
        'ItemID = fc.SelectedID(ItemIDComboBox)
        'AccountID = ac.ProvForDepreciationAcID
        'TransTypeID = tt.AssetDepreciation
        MemberID = 1
        'Quan = 1
        'Rate = ChargesDue ' lc.ServiceFee
        SalePrice = 0
        TotalAmt = FormatNumber(Quan, 2) * FormatNumber(Rate, 2)

        'Amount = 0
        'these are default for OB
        TaxID = 1
        TaxRate = 0
        TaxAmt = 0
        'CurrencyID  = 0
        'ExRate  = 0
        'ExRateDir  = False
        Memo = ItemIDComboBox.SelectedItem & " Depreciation by " & TotalAmt
        CustMsg = Memo
        DrCrID = 2 'Debit Service Fee AR
        TransOwnerID = 1 'MemberID
        'MemberLoanID = 1
        MemberSavingID = 1
        MemberDepositID = 1
        MemberShareID = 1
        ProductShareID = 1
        QuanNow = 1
        QuanBal = 1

        If JournalID = 0 Then myGuid = String.Empty 'this is important to ensure we come back with a new JournalID

        'ServiceFeeWJID = CallSetJournalValues()
        'JournalID = ServiceFeeWJID

        'Call SaveServiceFeeWBSPL()




        If JournalID = 0 Then myGuid = String.Empty 'this is important to ensure we come back with a new JournalID
        TransOwnerID = 1

        '        JournalID =
        'SetJournalValues(JournalID, Dated, DateDue, JournalNo, AccountID, DrCrID, TotalAmt, AmtDue, PONo, ChequeNo, TransTypeID, CustomerID, MemberID, SupplierID, EmployeeID, TenantID, LandLordID, StudentID, HoldingCoID, TeacherID, DonorID, GranteeID, PatientID, DoctorID, RelatedJournal, Converted, Memo, CustMsg, ClassID, PayMethodID, BillRecd, Delivered, Void, Refundable, Refunded, Reconciled, Posted, FYClosed, ToBePrinted, CurrencyID, ExRateDir, ExRate, isReversed, isReverse, isCommissionPaid, ObjectiveID, ProjectID, ActivityID, AmtTendered, ChangeDue, Locked, SectionID, myCompanyID, PropertyID, UnitID, isMemorised, isServiceFund, isLegalFee, isGoodwillFee, isRemitted, BillCleared, AmtRemitted, isLetFee, isOtherInvoices, isMgtComm, isCollComm, isPenalty, OwnerID, PenaltyChargeable, NextPenaltyDate, penaltyDate, Agency, Commission, RemitDue, StartDate, EndDate, isRental, InActive, PreparedByID, ApprovedByID, AuthorisedByID, AuditedByID, ApprovalStatusID, SlipID, BulkTypeID, Note, ReconcileID, ClosedFY, BillToID, AuditTrail, TransOwnerID, BranchID, NonDCID, DrCrActionID, PayBal, DrCrBal, DelBal, Attachment, myGuid, ReturnNewID, RecordNoFld)

    End Sub
    Private Function CallSetJournalValues(ByVal TopUpLoanID As Integer) As Integer

        If JournalID = 0 Then myGuid = String.Empty 'this is important to ensure we come back with a new JournalID

        Approved = True
        'JournalStatusID = 3 'Authorised Already
        'PreparedByID = UserID
        'ApprovedByID = UserID
        'AuthorisedByID = UserID
        'Dim ReturnNewID As Boolean = False
        'Dim RecordNoFld As String = String.Empty

        'ReturnNewID = True
        'RecordNoFld = "JournalNo"

        'saved =
        '    SaveJournal(JournalID, Dated, DateDue, JournalNo, AccountID, DrCrID, TotalAmt, AmtDue, PONo, ChequeNo, TransTypeID, CustomerID, MemberID, SupplierID, EmployeeID, TenantID, LandLordID, StudentID, HoldingCoID, TeacherID, DonorID, GranteeID, PatientID, DoctorID, RelatedJournal, Converted, Memo, CustMsg, ClassID, PayMethodID, BillRecd, Delivered, Void, Refundable, Refunded, Reconciled, Posted, FYClosed, ToBePrinted, CurrencyID, ExRateDir, ExRate, isReversed, isReverse, isCommissionPaid, ObjectiveID, ProjectID, ActivityID, AmtTendered, ChangeDue, Locked, SectionID, myCompanyID, PropertyID, UnitID, isMemorised, isServiceFund, isLegalFee, isGoodwillFee, isRemitted, BillCleared, AmtRemitted, isLetFee, isOtherInvoices, isMgtComm, isCollComm, isPenalty, OwnerID, PenaltyChargeable, NextPenaltyDate, penaltyDate, Agency, Commission, RemitDue, StartDate, EndDate, isRental, InActive, PreparedByID, ApprovedByID, AuthorisedByID, AuditedByID, ApprovalStatusID, SlipID, BulkTypeID, Note, ReconcileID, ClosedFY, BillToID, AuditTrail, TransOwnerID, BranchID, NonDCID, DrCrActionID, PayBal, DrCrBal, DelBal, Attachment, myGuid, ReturnNewID, RecordNoFld)

        Return saved

    End Function
    Private Sub SaveDepreciationBSPL()

        'Debit Service Fee AR
        DrCrID = 1

        Amount = FormatNumber(Rate, 2) * FormatNumber(Quan, 2)
        AmtDue = Amount
        ListPos = 0
        '   AccountID = ac.ProvForDepreciationAcID
        Description = Memo
        ItemID = fc.SelectedID(ItemIDComboBox)
        TransOwnerID = 1
        DeliveryModeID = 1
        MemberLoanID = 1
        MemberSavingID = 1
        MemberDepositID = 1
        MemberShareID = 1
        ProductShareID = 1
        QuanNow = 1
        QuanBal = 1
        '  TransTypeID = tt.AssetDepreciation
        Description = Memo
        BSSaved = CallSaveJournalBS()

        JournalBSID = 0

        'Credit Service Fee Income
        '    AccountID = ac.DepreciationExpAcID
        DrCrID = 2  'this is already assigned when the OBOther is saved
        ListPos = 0
        Frequency = FormatNumber(Quan, 2)    'Patrick Changed 19 Oct 2016 From 1 to Quan
        Rate = FormatNumber(Rate, 2)
        Amount = Frequency * Rate
        BasisID = 1
        GrantID = 1
        LevelID = 1
        GrantCode = "None"
        BudgetLine = "None"
        BudgetCode = "None"
        'ItemID = 9 'Loan Processing Fee

        PLSaved = CallSaveJournalPL()

        JournalPLID = 0

    End Sub
    Private Function CallSaveJournalBS() As Integer
        If JournalBSID = 0 Then myGuid = ""
        'If am.ApprovalLevelsID > 1 Then 'Approval needed
        '    'Never Edit the Prepared Column
        '    Select Case am.ApprovalLevelsID
        '        Case 2 'Approval Only therefore the status changes to 3 directly
        '            JournalStatusID = 1
        '            PreparedByID = UserID
        '            ApprovedByID = 0
        '            AuthorisedByID = 0
        '        Case 3 'Approval in 2 stages
        '            JournalStatusID = 1
        '            PreparedByID = UserID
        '            ApprovedByID = 0
        '            AuthorisedByID = 0
        '    End Select

        'Else 'No Approval needed so set approved to True the Approved
        '    Approved = True
        '    JournalStatusID = 3 'Authorised Already
        '    PreparedByID = UserID
        '    ApprovedByID = UserID
        '    AuthorisedByID = UserID

        'End If

        '        Dim saved As Integer = 0

        '        saved =
        'SaveJournalBS(JournalBSID, Dated, JournalID, ItemID, AccountID, DrCrID, TransTypeID, TransOwnerID, Description, Quan, Rate, Amount, TaxID, TaxRate, TaxAmt, CurrencyID, ExRate, ExRateDir, SalePrice, SaleTaxID, SaleTax, TotalAmt, RelatedBS, QuanBal, QuanDelivered, QuanNow, PackedWeight, PackedVolume, DeliveryModeID, MemberShareID, MemberDepositID, MemberLoanID, ProductShareID, PropertyID, UnitID, PatientVisitID, StudentYearTermClassStreamID, SectionID, Reconciled, ObjectiveID, ProjectID, ActivityID, GroupItemID, isRental, isMgtComm, isCollComm, DepositCrM, isServiceFund, isLegalFee, isGoodwillFee, isLetFee, isOpeningBal, BillID, SFAccountID, OwnerID, StartDate, EndDate, BPPackSize, MeasureFromID, ConverseRateID, MeasureRate, ConverseDir, SlipID, EmployeeID, isRemmitted, isTaxRemitted, PackagingDescription, BranchID, QuanBudget, RateBudget, SalePriceBudget, BudgetID, ListPos, DrCrBal, DelBal, Report, AssetBSID, myGUID, ReturnNewID, RecordNoFld) ', ReturnNewID, RecordNoFld) ', ReturnNewID, RecordNoFld) ', ReturnNewID, RecordNoFld)

        '        Return saved

    End Function

    Private Function CallSaveJournalPL() As Integer
        If JournalPLID = 0 Then myGuid = ""

        'Dim saved As Integer =
        '   SaveJournalPL(JournalPLID, Dated, JournalID, AccountID, DrCrID, TransTypeID, ItemID, ItemExpAcName, Description, Frequency, Rate, OHCost, Amount, TaxID, TaxRate, TaxAmt, TotalAmt, AmtDue, StartDate, EndDate, CurrencyID, ExRate, ExRateDir, TransOwnerID, MemberShareID, MemberLoanID, MemberDepositID, PatientVisitID, StudentYearTermClassStreamID, Delivered, IsProposal, IsDonorBudget, isOwnerBudget, BasisID, AmtAllocated, GrantID, LevelID, GrantCode, ProjectID, BudgetCode, BudgetLine, ObjectiveID, ActivityID, myCompanyID, SectionID, BranchID, isRental, isMgtComm, isCollComm, DepositCrM, isServiceFund, isLegalFee, isGoodwillFee, isLetFee, isOpeningBal, BillID, SFAccountID, OwnerID, PropertyID, UnitID, ConverseRateID, ProductShareID, SlipID, EmployeeID, isRemmitted, isTaxRemitted, FrequencyBudget, RateBudget, BudgetID, InActive, QuanBal, QuanDelivered, PackedVolume, ListPos, GroupItemID, AssetPLID, myGuid, ReturnNewID, RecordNoFld) ') ', ReturnNewID, RecordNoFld)

        'Return saved

    End Function

#Region "ProceduresCollection"

    ''' <summary>
    ''' Calls the Record Save procedure from the Module
    ''' </summary>
    ''' <param name="Opt"></param>
    ''' <remarks></remarks>
    Private Sub SaveRecord(ByVal Opt As String)

        If Not AssignItemDepreciationValues() Then Exit Sub


        mainMDI.StatusLabel.ForeColor = Color.Black
        If Me.Text.EndsWith(" : Clone") Then DepreciationID = 0

        'ReturnNewID = True ' : uncomment this line if you need ID of the new saved record returned
        'RecordNoFld = "myGuid"' : uncomment this line if you need record numbering using PK suffix

        Dim saved As Integer = _
         SaveItemDepreciation(DepreciationID, ItemID, isLeased, LeaseStartDate, LeaseEndDate, StartingBookValue, AccumulatedDepreciation, CurrentBookValue, UsefulLife, SalvageValue, UsefulLifeUnits, RemainingLife, DepreciationMethodID, Dated, StartDate, EndDate, DepreciationAccountID, DepreciationRate, DepreciationExpense, myGuid) ', ReturnNewID) ', RecordNoFld)

        ReturnNewID = False
        RecordNoFld = String.Empty

        If saved > 0 Then
            mainMDI.StatusLabel.Text = "Item Depreciation successfully saved"
            Call SaveDepreciationJournal()
            Call SaveDepreciationBSPL()
            If _isImport Then Exit Sub
            If Opt = "Close" Then
                Me.Close()
            Else
                'move to new record
                DepreciationID = 0
                Me.Tag = 0
                Me.Text = Me.Text.Substring(0, Me.Text.IndexOf(":") - 1)
                Me.Text &= " : Add"
                Call ResetForm()
            End If
        Else
            mainMDI.StatusLabel.Text = "ItemDepreciation could not be saved"
            Me.Close()
        End If



    End Sub

    ''' <summary>
    ''' Sets record to Preview reports
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub PreviewProc()

    End Sub

    ''' <summary>
    ''' Saves a pdf copy of record to selected location using CyrstalReports
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub pdfProc()

    End Sub

    ''' <summary>
    ''' Emails a pdf copy of the record using CrystalReports
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EmailProc()

    End Sub

    ''' <summary>
    ''' Sends record to defaul printer using CrystalReports
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub PrintProc()

    End Sub

    ''' <summary>
    ''' Activates the record if inactive
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ActivateProc()

        If Me.ActiveCheckBox.Checked Then
            Me.ActiveCheckBox.Checked = False
            '   Me.ActivateButton.Image = Global.Bankopa.My.Resources.Activate
            Me.ActivateButton.Text = "Activate"
        Else
            Me.ActiveCheckBox.Checked = True
            '  Me.ActivateButton.Image = Global.Bankopa.My.Resources.Deactivate
            Me.ActivateButton.Text = "Deactivate"
        End If

    End Sub

    ''' <summary>
    ''' Cut the selected text to the ClipBoard
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CutProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Cut()
        Me.UndoTextButton.Enabled = True
        Me.UndoNavButton.Enabled = True
        hasChanged += 1

    End Sub

    ''' <summary>
    ''' Copy the selected text to the ClipBoard
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CopyProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Copy()
        hasChanged += 1

    End Sub

    ''' <summary>
    ''' Paste ClipBoard content to the TextBox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub PasteProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Paste()
        Me.UndoTextButton.Enabled = True
        Me.UndoNavButton.Enabled = True
        hasChanged += 1

    End Sub

    ''' <summary>
    ''' Undo the last edit procedure (Cut, Paste, Type)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub UndoProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Undo()
        Me.UndoTextButton.Enabled = False
        Me.UndoNavButton.Enabled = False
        Me.RedoTextButton.Enabled = True
        Me.RedoNavButton.Enabled = True

        hasChanged += 1

    End Sub

    ''' <summary>
    ''' Redo the last edit (Paste) / Undone procure)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub RedoProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Undo()
        Me.UndoTextButton.Enabled = True
        Me.UndoNavButton.Enabled = True
        Me.RedoNavButton.Enabled = False
        Me.RedoTextButton.Enabled = False

        hasChanged += 1

    End Sub

#End Region

#Region "ResetButtonStatuses"

    ''' <summary>
    ''' Resets Proc, SaveCloseButton, ResetButton to status requested
    ''' </summary>
    ''' <param name="status"></param>
    ''' <remarks></remarks>
    Private Sub SaveReset(ByVal status As Boolean)

        Me.SaveCloseButton.Enabled = status
        Me.SaveNewButton.Enabled = status
        Me.ResetButton.Enabled = status

    End Sub

    ''' <summary>
    ''' Resets CutNavButton, CutPanelButton, CopyNavPanel, CopyPanelButton to status requested
    ''' </summary>
    ''' <param name="status"></param>
    ''' <remarks></remarks>
    Private Sub CutCopyReset(ByVal status As Boolean)

        Me.CutNavButton.Enabled = status
        Me.CutTextButton.Enabled = status
        Me.CopyNavButton.Enabled = status
        Me.CopyTextButton.Enabled = status

    End Sub

    ''' <summary>
    ''' Resets PreviewNavButton, PreviewPanelButton, pdfNavButton, pdfPanelButton,
    ''' EmailNavButton, EmailPanelButton, PrintNavButton, PrintPanelButton to status requested
    ''' </summary>
    ''' <param name="status"></param>
    ''' <remarks></remarks>
    Private Sub PrintReset(ByVal status As Boolean)

        Me.PreviewNavButton.Enabled = status
        Me.PreviewPanelButton.Enabled = status
        Me.pdfNavButton.Enabled = status
        Me.pdfPanelButton.Enabled = status
        Me.EmailNavButton.Enabled = status
        Me.EmailPanelButton.Enabled = status
        Me.PrintNavButton.Enabled = status
        Me.PrintPanelButton.Enabled = status

    End Sub

    ''' <summary>
    ''' Resets PasteNavButton, PastePanelButton to status requested
    ''' </summary>
    ''' <param name="status"></param>
    ''' <remarks></remarks>
    Private Sub PasteReset(ByVal status As Boolean)
        Me.PasteNavButton.Enabled = status
        Me.PasteTextButton.Enabled = status
    End Sub

#End Region









End Class
