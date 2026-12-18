Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Data.SqlClient

Public Class ItemDepreciationList

    Dim allRows, selectedRows As Integer 'Counts no of rows in datagridview; Counts no of rows selected
    Dim hasActive As Boolean = False 'Active Bit type Column should be named _Active; True if column exist
    Dim hasAudit As Boolean = False 'Audit Bit type Column should be named _Audit; True if column exist
    Dim hasAccess As Boolean = False 'Access Bit type Column should be named _Access; True if column exist
    Dim hasNote As Boolean = False 'Notes Bit type Column should be named _Notes; True if column exist
    Dim ItemDepreciationRows As Integer = 0
    Dim frmShown As Boolean = False
    Dim frmClosing As Boolean = False

    Public _myParentID As Integer = 0 'set from requesting procedure to filter records by set ParentID

    Property myParentID As Integer
        Get
            Return _myParentID
        End Get
        Set(ByVal value As Integer)
            _myParentID = value
        End Set
    End Property

#Region "FormProcedures"

    ''' <summary>
    ''' Loads the form and sets Initial state
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemDepreciationList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Call FillItemDepreciationGrid(Nothing) ' initial myGuid value is empty
        Call FillFilterCombo
        Call DAddHandlers



        Me.PreviewItemButton.Visible = False
        Me.InlineEditButton.Visible = False
    End Sub

    ''' <summary>
    ''' Filters the list by the selected parameters
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FillFilterCombo()
        Dim filterItems As String() = {"Item", "Depreciation Method", "Starting Book Value", "Useful Life", "Salvage Value", "Useful Life Units", "Remaining Life", "Dated", "Start Date", "End Date", "Depreciation Account", "Depreciation Rate", "Depreciation Expense", "Depreciation Method", "Description", "Item", "Depreciation Method", "Starting Book Value", "Useful Life", "Salvage Value", "Useful Life Units", "Remaining Life", "Dated", "Start Date", "End Date", "Depreciation Account", "Depreciation Rate", "Depreciation Expense", "Depreciation Method", "Description", "Item", "is Leased", "Lease Start Date", "Lease End Date", "Starting Book Value", "Accumulated Depreciation", "Current Book Value", "Useful Life", "Salvage Value", "Useful Life Units", "Remaining Life", "Depreciation Method", "Dated", "Start Date", "End Date", "Depreciation Account", "Depreciation Rate", "Depreciation Expense"}
        Me.ItemDepreciationFilterByComboBox.Items.AddRange(filterItems)
    End Sub

    Private Sub ItemDepreciationList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        frmShown = True
    End Sub


    ''' <summary>
    ''' Fills the ItemDepreciationDataGridView with all data if called for the first time, or filters and appends rows if updating
    ''' </summary>
    ''' <param name="myID">Send nothing if it is new form load; send ID = 0 if new; ID > 0 if edited</param>
    ''' <remarks></remarks>
    Private Sub FillItemDepreciationGrid(Optional ByVal myID As Object = Nothing)

        Dim mySQL As String = String.Empty
        Dim cmd As Object = Nothing
        Dim dr As Object = Nothing
        Dim odr As Object = Nothing
        Me.RefreshButton.BackColor = SystemColors.Control

        mySQL = "SELECT [ItemDepreciation].[DepreciationID], (SELECT [ItemName] FROM [Items] WHERE [Items].[ItemID] = [ItemDepreciation].[ItemID]) As ItemID, [ItemDepreciation].[isLeased], [ItemDepreciation].[LeaseStartDate], [ItemDepreciation].[LeaseEndDate], [ItemDepreciation].[StartingBookValue], [ItemDepreciation].[AccumulatedDepreciation], [ItemDepreciation].[CurrentBookValue], [ItemDepreciation].[UsefulLife], [ItemDepreciation].[SalvageValue], [ItemDepreciation].[UsefulLifeUnits], [ItemDepreciation].[RemainingLife], (SELECT [DepreciationMethod] FROM [ItemDepreciationMethod] WHERE [ItemDepreciationMethod].[DepreciationMethodID] = [ItemDepreciation].[DepreciationMethodID]) As DepreciationMethodID, [ItemDepreciation].[Dated], [ItemDepreciation].[StartDate], [ItemDepreciation].[EndDate], (SELECT [Account] FROM [Account] WHERE [Account].[AccountID] = [ItemDepreciation].[DepreciationAccountID]) As DepreciationAccountID, [ItemDepreciation].[DepreciationRate], [ItemDepreciation].[DepreciationExpense], [ItemDepreciation].[myGuid], [ItemDepreciation].[LastUpdated] FROM ItemDepreciation"

        If myID Is Nothing Then
            'mySQL &= " WHERE [DepreciationID] > 1"
        ElseIf myID = "0" Then 'this is a new record, select max
            mySQL &= " WHERE [DepreciationID] = (SELECT MAX([DepreciationID]) FROM ItemDepreciation)"
        Else 'updated record, update the grid
            mySQL &= " WHERE [DepreciationID] IN (" & myID & ")"
        End If

        Try

            'select the database type here...
            cmd = New OleDbCommand(mySQL, con)
            If con.State = ConnectionState.Closed Then con.Open()
            dr = CType(odr, OleDbDataReader) 'type conversion, however it is still not invoking intellisense...

            'main code is now independent of database type
            dr = cmd.ExecuteReader()
            Dim r As Integer = 0

            If myID Is Nothing Then
                Me.ItemDepreciationDataGridView.Rows.Clear()
                ItemDepreciationRows = 0
            End If

            Do While dr.Read
                ItemDepreciationRows = Me.ItemDepreciationDataGridView.RowCount
                'test whether we are doing a new load, adding a new row or editing existing row
                If myID Is Nothing Then
                    Me.ItemDepreciationDataGridView.Rows.Add()
                    r = ItemDepreciationRows
                    ReDim Preserve myGrid(colCount, r)
                ElseIf myID = "0" Then 'this is a new record, select max
                    Me.ItemDepreciationDataGridView.Rows.Add()
                    r = ItemDepreciationRows
                    ReDim Preserve myGrid(colCount, r)
                Else 'updated record, update the grid
                    r = curIndex
                End If

                'the row index from above procedure is used to set values of all the columns below
                Me.ItemDepreciationDataGridView(Me.dgvSNoItemDepreciation.DisplayIndex, r).Value = r + 1
                'Increment the Columns (c), r = grid index
                If Not IsDBNull(dr("DepreciationID")) Then
                    Me.ItemDepreciationDataGridView(dgvDepreciationIDItemDepreciationTextBox.DisplayIndex, r).Value = dr("DepreciationID")
                    myGrid(dgvDepreciationIDItemDepreciationTextBox.DisplayIndex, r) = dr("DepreciationID")
                End If

                If Not IsDBNull(dr("ItemID")) Then
                    Me.ItemDepreciationDataGridView(dgvItemIDItemDepreciationTextBox.DisplayIndex, r).Value = dr("ItemID")
                    myGrid(dgvItemIDItemDepreciationTextBox.DisplayIndex, r) = dr("ItemID")
                End If

                If Not IsDBNull(dr("isLeased")) Then
                    Me.ItemDepreciationDataGridView(dgvisLeasedItemDepreciationCheckBox.DisplayIndex, r).Value = dr("isLeased")
                    myGrid(dgvisLeasedItemDepreciationCheckBox.DisplayIndex, r) = dr("isLeased")
                End If

                If Not IsDBNull(dr("LeaseStartDate")) Then
                    Me.ItemDepreciationDataGridView(dgvLeaseStartDateItemDepreciationTextBox.DisplayIndex, r).Value = CDate(dr("LeaseStartDate")).ToString("dd MMM yy")
                    myGrid(dgvLeaseStartDateItemDepreciationTextBox.DisplayIndex, r) = CDate(dr("LeaseStartDate")).ToString("dd MMM yy")
                End If

                If Not IsDBNull(dr("LeaseEndDate")) Then
                    Me.ItemDepreciationDataGridView(dgvLeaseEndDateItemDepreciationTextBox.DisplayIndex, r).Value = CDate(dr("LeaseEndDate")).ToString("dd MMM yy")
                    myGrid(dgvLeaseEndDateItemDepreciationTextBox.DisplayIndex, r) = CDate(dr("LeaseEndDate")).ToString("dd MMM yy")
                End If

                If Not IsDBNull(dr("StartingBookValue")) Then
                    Me.ItemDepreciationDataGridView(dgvStartingBookValueItemDepreciationTextBox.DisplayIndex, r).Value = dr("StartingBookValue")
                    myGrid(dgvStartingBookValueItemDepreciationTextBox.DisplayIndex, r) = dr("StartingBookValue")
                End If

                If Not IsDBNull(dr("AccumulatedDepreciation")) Then
                    Me.ItemDepreciationDataGridView(dgvAccumulatedDepreciationItemDepreciationTextBox.DisplayIndex, r).Value = dr("AccumulatedDepreciation")
                    myGrid(dgvAccumulatedDepreciationItemDepreciationTextBox.DisplayIndex, r) = dr("AccumulatedDepreciation")
                End If

                If Not IsDBNull(dr("CurrentBookValue")) Then
                    Me.ItemDepreciationDataGridView(dgvCurrentBookValueItemDepreciationTextBox.DisplayIndex, r).Value = dr("CurrentBookValue")
                    myGrid(dgvCurrentBookValueItemDepreciationTextBox.DisplayIndex, r) = dr("CurrentBookValue")
                End If

                If Not IsDBNull(dr("UsefulLife")) Then
                    Me.ItemDepreciationDataGridView(dgvUsefulLifeItemDepreciationTextBox.DisplayIndex, r).Value = dr("UsefulLife")
                    myGrid(dgvUsefulLifeItemDepreciationTextBox.DisplayIndex, r) = dr("UsefulLife")
                End If

                If Not IsDBNull(dr("SalvageValue")) Then
                    Me.ItemDepreciationDataGridView(dgvSalvageValueItemDepreciationTextBox.DisplayIndex, r).Value = dr("SalvageValue")
                    myGrid(dgvSalvageValueItemDepreciationTextBox.DisplayIndex, r) = dr("SalvageValue")
                End If

                If Not IsDBNull(dr("UsefulLifeUnits")) Then
                    Me.ItemDepreciationDataGridView(dgvUsefulLifeUnitsItemDepreciationTextBox.DisplayIndex, r).Value = dr("UsefulLifeUnits")
                    myGrid(dgvUsefulLifeUnitsItemDepreciationTextBox.DisplayIndex, r) = dr("UsefulLifeUnits")
                End If

                If Not IsDBNull(dr("RemainingLife")) Then
                    Me.ItemDepreciationDataGridView(dgvRemainingLifeItemDepreciationTextBox.DisplayIndex, r).Value = dr("RemainingLife")
                    myGrid(dgvRemainingLifeItemDepreciationTextBox.DisplayIndex, r) = dr("RemainingLife")
                End If

                If Not IsDBNull(dr("DepreciationMethodID")) Then
                    Me.ItemDepreciationDataGridView(dgvDepreciationMethodIDItemDepreciationTextBox.DisplayIndex, r).Value = dr("DepreciationMethodID")
                    myGrid(dgvDepreciationMethodIDItemDepreciationTextBox.DisplayIndex, r) = dr("DepreciationMethodID")
                End If

                If Not IsDBNull(dr("Dated")) Then
                    Me.ItemDepreciationDataGridView(dgvDatedItemDepreciationTextBox.DisplayIndex, r).Value = CDate(dr("Dated")).ToString("dd MMM yy")
                    myGrid(dgvDatedItemDepreciationTextBox.DisplayIndex, r) = CDate(dr("Dated")).ToString("dd MMM yy")
                End If

                If Not IsDBNull(dr("StartDate")) Then
                    Me.ItemDepreciationDataGridView(dgvStartDateItemDepreciationTextBox.DisplayIndex, r).Value = CDate(dr("StartDate")).ToString("dd MMM yy")
                    myGrid(dgvStartDateItemDepreciationTextBox.DisplayIndex, r) = CDate(dr("StartDate")).ToString("dd MMM yy")
                End If

                If Not IsDBNull(dr("EndDate")) Then
                    Me.ItemDepreciationDataGridView(dgvEndDateItemDepreciationTextBox.DisplayIndex, r).Value = CDate(dr("EndDate")).ToString("dd MMM yy")
                    myGrid(dgvEndDateItemDepreciationTextBox.DisplayIndex, r) = CDate(dr("EndDate")).ToString("dd MMM yy")
                End If

                If Not IsDBNull(dr("DepreciationAccountID")) Then
                    Me.ItemDepreciationDataGridView(dgvDepreciationAccountIDItemDepreciationTextBox.DisplayIndex, r).Value = dr("DepreciationAccountID")
                    myGrid(dgvDepreciationAccountIDItemDepreciationTextBox.DisplayIndex, r) = dr("DepreciationAccountID")
                End If

                If Not IsDBNull(dr("DepreciationRate")) Then
                    Me.ItemDepreciationDataGridView(dgvDepreciationRateItemDepreciationTextBox.DisplayIndex, r).Value = dr("DepreciationRate")
                    myGrid(dgvDepreciationRateItemDepreciationTextBox.DisplayIndex, r) = dr("DepreciationRate")
                End If

                If Not IsDBNull(dr("DepreciationExpense")) Then
                    Me.ItemDepreciationDataGridView(dgvDepreciationExpenseItemDepreciationTextBox.DisplayIndex, r).Value = dr("DepreciationExpense")
                    myGrid(dgvDepreciationExpenseItemDepreciationTextBox.DisplayIndex, r) = dr("DepreciationExpense")
                End If

                If Not IsDBNull(dr("myGuid")) Then
                    Me.ItemDepreciationDataGridView(dgvmyGuidItemDepreciationTextBox.DisplayIndex, r).Value = dr("myGuid")
                    myGrid(dgvmyGuidItemDepreciationTextBox.DisplayIndex, r) = dr("myGuid")
                End If


                If r Mod 2 = 0 Then
                    Me.ItemDepreciationDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.Linen
                Else
                    Me.ItemDepreciationDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.White
                End If

                ItemDepreciationRows += 1

            Loop

            ItemDepreciationRows = r + 1
            Call NavigationItems()

            'remove the refresh text which triggers this procedure to be called

        Catch ex As Exception

            'close depending on the database type
            If cmd IsNot Nothing Then cmd.Dispose()
            If con.State = ConnectionState.Open Then con.Close()

        Finally

            If Not dr Is Nothing Then dr = Nothing
            'close depending on the database type
            If cmd IsNot Nothing Then cmd.Dispose()
            If con.State = ConnectionState.Open Then con.Close()

        End Try

    End Sub

    ''' <summary>
    ''' Refreshes the Item Depreciation List based on search or update parameters
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub RefreshItemDepreciationList()

        Dim r As Integer = 0
        Me.RefreshButton.BackColor = SystemColors.Control

        If Me.ItemDepreciationFilterByTextBox.Text.Trim.Length > 0 Then

            Me.ItemDepreciationFilterByTextBox.Clear()
            Me.ItemDepreciationFilterByComboBox.SelectedIndex = -1
            Me.ItemDepreciationFilterByComboBox.Text = "-Select Filter-"
            Exit Sub

        Else

            Me.ItemDepreciationDataGridView.Select()
            Call FillItemDepreciationGrid(Me.RefreshButton.Tag)

        End If

        Exit Sub

        Me.ItemDepreciationDataGridView.Rows.Clear()
        For r = 0 To myGrid.GetLength(1) - 1

            Me.ItemDepreciationDataGridView.Rows.Add()

            Me.ItemDepreciationDataGridView(Me.dgvSNoItemDepreciation.DisplayIndex, r).Value = r + 1
            Me.ItemDepreciationDataGridView(Me.dgvItemIDItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvItemIDItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvisLeasedItemDepreciationCheckBox.DisplayIndex, r).Value = myGrid(Me.dgvisLeasedItemDepreciationCheckBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvLeaseStartDateItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvLeaseStartDateItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvLeaseEndDateItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvLeaseEndDateItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvStartingBookValueItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvStartingBookValueItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvAccumulatedDepreciationItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvAccumulatedDepreciationItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvCurrentBookValueItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvCurrentBookValueItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvUsefulLifeItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvUsefulLifeItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvSalvageValueItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvSalvageValueItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvUsefulLifeUnitsItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvUsefulLifeUnitsItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvRemainingLifeItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvRemainingLifeItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvDepreciationMethodIDItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvDepreciationMethodIDItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvDatedItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvDatedItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvStartDateItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvStartDateItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvEndDateItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvEndDateItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvDepreciationAccountIDItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvDepreciationAccountIDItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvDepreciationRateItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvDepreciationRateItemDepreciationTextBox.DisplayIndex, r)
            Me.ItemDepreciationDataGridView(Me.dgvDepreciationExpenseItemDepreciationTextBox.DisplayIndex, r).Value = myGrid(Me.dgvDepreciationExpenseItemDepreciationTextBox.DisplayIndex, r)

            If Me.ItemDepreciationDataGridView.Rows.Count Mod 2 = 0 Then
                Me.ItemDepreciationDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.Linen
            Else
                Me.ItemDepreciationDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.White
            End If

        Next

        Me.ItemDepreciationBindingNavigatorCountItem.Text = " of {" & r & "}"

    End Sub

#Region "Navigation Movement"

    Dim curIndex As Integer = 0
    Dim curIndexChanged As Boolean = False
    Private Sub BindingNavigatorMoveFirstItem_Click(sender As System.Object, e As System.EventArgs) Handles BindingNavigatorMoveFirstItem.Click
        curIndex = 0
        curIndexChanged = True
        'Me.ItemDepreciationDataGridView.Rows(curIndex).Selected = True'Does not change selectedIndex!
        Me.ItemDepreciationDataGridView.CurrentCell = Me.ItemDepreciationDataGridView.Rows(curIndex).Cells(0)
    End Sub

    Private Sub BindingNavigatorMovePreviousItem_Click(sender As System.Object, e As System.EventArgs) Handles BindingNavigatorMovePreviousItem.Click
        curIndex = Me.ItemDepreciationDataGridView.CurrentRow.Index - 1
        curIndexChanged = True
        Me.ItemDepreciationDataGridView.CurrentCell = Me.ItemDepreciationDataGridView.Rows(curIndex).Cells(0)
    End Sub

    Private Sub BindingNavigatorPositionItem_Click(sender As System.Object, e As System.EventArgs) Handles BindingNavigatorPositionItem.Click

    End Sub

    Private Sub BindingNavigatorPositionItem_Enter(sender As Object, e As System.EventArgs) Handles BindingNavigatorPositionItem.Enter

    End Sub

    Private Sub BindingNavigatorPositionItem_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles BindingNavigatorPositionItem.KeyDown

    End Sub

Private Sub BindingNavigatorPositionItem_TextChanged(sender As Object, e As System.EventArgs) Handles BindingNavigatorPositionItem.TextChanged
        If Not frmShown Or frmClosing Then Exit Sub
        If Me.BindingNavigatorPositionItem.Text.Trim.Length = 0 Then Exit Sub
        If Not IsNumeric(Me.BindingNavigatorPositionItem.Text) Then
            Beep()
            Me.BindingNavigatorPositionItem.Text = Me.ItemDepreciationDataGridView.CurrentRow.Index + 1
        End If
        curIndex = Me.BindingNavigatorPositionItem.Text - 1
        curIndexChanged = True
        Me.ItemDepreciationDataGridView.CurrentCell = Me.ItemDepreciationDataGridView.Rows(curIndex).Cells(0)
    End Sub
    Private Sub BindingNavigatorPositionItem_Leave(sender As Object, e As System.EventArgs) Handles BindingNavigatorPositionItem.Leave
        If Not frmShown Or frmClosing Then Exit Sub
        If Me.BindingNavigatorPositionItem.Text.Trim.Length = 0 Then Me.BindingNavigatorPositionItem.Text = Me.ItemDepreciationDataGridView.CurrentRow.Index + 1
    End Sub

    Private Sub BindingNavigatorMoveNextItem_Click(sender As System.Object, e As System.EventArgs) Handles BindingNavigatorMoveNextItem.Click
        curIndex = Me.ItemDepreciationDataGridView.CurrentRow.Index + 1
        curIndexChanged = True
        Me.ItemDepreciationDataGridView.CurrentCell = Me.ItemDepreciationDataGridView.Rows(curIndex).Cells(0)
    End Sub

    Private Sub BindingNavigatorMoveLastItem_Click(sender As System.Object, e As System.EventArgs) Handles BindingNavigatorMoveLastItem.Click
        curIndex = ItemDepreciationRows - 1
        curIndexChanged = True
        Me.ItemDepreciationDataGridView.CurrentCell = Me.ItemDepreciationDataGridView.Rows(curIndex).Cells(0)
    End Sub

    Private Sub NavigationItems()

        Me.BindingNavigatorPositionItem.Text = curIndex + 1
        Me.ItemDepreciationBindingNavigatorCountItem.Text = " of {" & ItemDepreciationRows & "}"

        If ItemDepreciationRows > 0 Then

            Me.BindingNavigatorPositionItem.Enabled = True
            Me.ItemDepreciationBindingNavigatorCountItem.Enabled = True

            If curIndex + 1 > 1 Then
                Me.BindingNavigatorMoveFirstItem.Enabled = True
                Me.BindingNavigatorMovePreviousItem.Enabled = True
            Else
                Me.BindingNavigatorMoveFirstItem.Enabled = False
                Me.BindingNavigatorMovePreviousItem.Enabled = False
            End If

            If curIndex + 1 < ItemDepreciationRows Then
                Me.BindingNavigatorMoveNextItem.Enabled = True
                Me.BindingNavigatorMoveLastItem.Enabled = True
            Else
                Me.BindingNavigatorMoveNextItem.Enabled = False
                Me.BindingNavigatorMoveLastItem.Enabled = False
            End If

        Else
            Me.BindingNavigatorPositionItem.Enabled = False
            Me.ItemDepreciationBindingNavigatorCountItem.Enabled = False
            Me.BindingNavigatorMoveFirstItem.Enabled = False
            Me.BindingNavigatorMoveNextItem.Enabled = False
            Me.BindingNavigatorMovePreviousItem.Enabled = False
            Me.BindingNavigatorMoveLastItem.Enabled = False
        End If

    End Sub

#End Region



    ''' <summary>
    ''' dAddHandlers for Mouse and KeyBoard Events
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub DAddHandlers()

        '    'Navigation Buttons
        AddHandler ItemDepreciationDataGridView.MouseClick, AddressOf MouseEventsHandler
        AddHandler pdfNavButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler ClearNavButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler PreviewNavButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler ExcelNavButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler EmailNavButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler PrintNavButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler VideoNavButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler HelpNavButton.MouseUp, AddressOf MouseEventsHandler
        'DGV Context Menu Buttons
        AddHandler SelectAllDGVButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler RefreshDGVButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler EditDGVButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler CloneDGVButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler DeleteDGVButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler PreviewDGVButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler EmailDGVButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler PrintDGVButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler ActivateDGVButton.MouseUp, AddressOf MouseEventsHandler
        'Side Buttons
        AddHandler AddButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler EditButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler EditButton.KeyUp, AddressOf KeyBoardEventsHandler
        AddHandler CloneButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler DelButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler RefreshButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler PreviewItemButton.MouseUp, AddressOf MouseEventsHandler
        AddHandler ActivateButton.MouseUp, AddressOf MouseEventsHandler

    End Sub


    ''' <summary>
    ''' sets the state of controls on the form, determine by user action
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ControlState()

        allRows = Me.ItemDepreciationDataGridView.Rows.Count
        selectedRows = Me.ItemDepreciationDataGridView.SelectedRows.Count

        If allRows = 0 Then
            '### NavButtons
            Me.ClearNavButton.Enabled = False
            Me.PreviewNavButton.Enabled = False
            Me.ExcelNavButton.Enabled = False
            Me.pdfNavButton.Enabled = False
            Me.EmailNavButton.Enabled = False
            Me.PrintNavButton.Enabled = False
            '### SideButtons
            Me.EditButton.Enabled = False
            Me.CloneButton.Enabled = False
            Me.RefreshButton.Enabled = False
            Me.DelButton.Enabled = False
            Me.InlineEditButton.Enabled = False
            Me.PreviewItemButton.Enabled = False

            '### isActive
            If hasActive Then
                Me.ActivateButton.Enabled = False
                Me.ActivateDGVButton.Enabled = False
            End If

            '#### dgvContextButtons
            Me.RefreshDGVButton.Enabled = False
            Me.SelectAllDGVButton.Enabled = False
            '
            Me.EditDGVButton.Enabled = False
            Me.CloneDGVButton.Enabled = False
            Me.DeleteDGVButton.Enabled = False
            '
            Me.PreviewDGVButton.Enabled = False
            Me.PdfDGVButton.Enabled = False
            Me.EmailDGVButton.Enabled = False
            Me.PrintDGVButton.Enabled = False
            '
            '#### colContextMenu
            Me.HideDGVColButton.Enabled = False
            Me.ShowDGVColButton.Enabled = False
            Me.GroupDGVColButton.Enabled = False
            Me.SortDGVColButton.Enabled = False
            Me.LockDGVColButton.Enabled = False
            Me.RestoreDGVColButton.Enabled = False

        ElseIf allRows > 0 AndAlso selectedRows = 0 Then
            '### NavButtons
            'Me.FilterByTextBox.Enabled = True
            Me.ClearNavButton.Enabled = False
            Me.PreviewNavButton.Enabled = False
            Me.ExcelNavButton.Enabled = False
            Me.pdfNavButton.Enabled = False
            Me.EmailNavButton.Enabled = False
            Me.PrintNavButton.Enabled = False
            '### SideButtons
            Me.EditButton.Enabled = False
            Me.CloneButton.Enabled = False
            Me.RefreshButton.Enabled = False
            Me.InlineEditButton.Enabled = True
            Me.PreviewItemButton.Enabled = False
            Me.DelButton.Enabled = False
            '### isActive
            If hasActive Then
                Me.ActivateButton.Enabled = False
                Me.ActivateDGVButton.Enabled = False
            End If
            '#### dgvContextButtons
            Me.RefreshDGVButton.Enabled = False
            Me.SelectAllDGVButton.Enabled = False
            '
            Me.AddDGVButton.Enabled = True
            Me.EditDGVButton.Enabled = False
            Me.CloneDGVButton.Enabled = False
            Me.DeleteDGVButton.Enabled = False
            '
            Me.PreviewDGVButton.Enabled = False
            Me.PdfDGVButton.Enabled = False
            Me.EmailDGVButton.Enabled = False
            Me.PrintDGVButton.Enabled = False
            '
            '#### colContextMenu
            Me.HideDGVColButton.Enabled = True
            Me.ShowDGVColButton.Enabled = True
            Me.GroupDGVColButton.Enabled = True
            Me.SortDGVColButton.Enabled = True
            Me.LockDGVColButton.Enabled = True
            Me.RestoreDGVColButton.Enabled = True
        ElseIf allRows > 0 AndAlso selectedRows = 1 Then
            '### NavButtons
            'Me.FilterByTextBox.Enabled = True
            Me.ClearNavButton.Enabled = True
            Me.PreviewNavButton.Enabled = True
            Me.ExcelNavButton.Enabled = True
            Me.pdfNavButton.Enabled = True
            Me.EmailNavButton.Enabled = True
            Me.PrintNavButton.Enabled = True
            '### SideButtons
            Me.EditButton.Enabled = True
            Me.CloneButton.Enabled = True
            Me.RefreshButton.Enabled = True
            Me.PreviewItemButton.Enabled = True
            Me.InlineEditButton.Enabled = True
            Me.DelButton.Enabled = True


            '#### dgvContextButtons
            Me.RefreshDGVButton.Enabled = True
            Me.SelectAllDGVButton.Enabled = True
            '
            Me.AddDGVButton.Enabled = True
            Me.EditDGVButton.Enabled = True
            Me.CloneDGVButton.Enabled = True
            Me.DeleteDGVButton.Enabled = True
            '
            Me.PreviewDGVButton.Enabled = True
            Me.PdfDGVButton.Enabled = True
            Me.EmailDGVButton.Enabled = True
            Me.PrintDGVButton.Enabled = True
            '
            '#### colContextMenu
            Me.HideDGVColButton.Enabled = True
            Me.ShowDGVColButton.Enabled = True
            Me.GroupDGVColButton.Enabled = True
            Me.SortDGVColButton.Enabled = True
            Me.LockDGVColButton.Enabled = True
            Me.RestoreDGVColButton.Enabled = True
        ElseIf allRows > 0 AndAlso selectedRows > 1 Then
            '### NavButtons
            'Me.FilterByTextBox.Enabled = True
            Me.ClearNavButton.Enabled = True
            Me.PreviewNavButton.Enabled = True
            Me.ExcelNavButton.Enabled = True
            Me.pdfNavButton.Enabled = True
            Me.EmailNavButton.Enabled = True
            Me.PrintNavButton.Enabled = True
            '### SideButtons
            Me.AddButton.Enabled = True
            Me.EditButton.Enabled = False
            Me.CloneButton.Enabled = False
            Me.RefreshButton.Enabled = True
            Me.PreviewItemButton.Enabled = False
            Me.InlineEditButton.Enabled = True
            Me.DelButton.Enabled = True

            '### isActive
            If hasActive Then
                Me.ActivateButton.Enabled = False
                Me.ActivateDGVButton.Enabled = False
            End If

            '#### dgvContextButtons
            Me.RefreshDGVButton.Enabled = True
            Me.SelectAllDGVButton.Enabled = True
            '
            Me.AddDGVButton.Enabled = True
            Me.EditDGVButton.Enabled = False
            Me.CloneDGVButton.Enabled = False
            Me.DeleteDGVButton.Enabled = True
            '
            Me.PreviewDGVButton.Enabled = False
            Me.PdfDGVButton.Enabled = True
            Me.EmailDGVButton.Enabled = True
            Me.PrintDGVButton.Enabled = True
            '
            'Me.ActiveCheckBox.Enabled = False
            '#### colContextMenu
            Me.HideDGVColButton.Enabled = True
            Me.ShowDGVColButton.Enabled = True
            Me.GroupDGVColButton.Enabled = True
            Me.SortDGVColButton.Enabled = True
            Me.LockDGVColButton.Enabled = True
            Me.RestoreDGVColButton.Enabled = True
        End If

    End Sub

    ''' <summary>
    ''' Closes form and necessary resources
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemsList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        frmClosing = True

    End Sub

#End Region

#Region "DataGridViewProcedures"


    Private Sub ItemDepreciationDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemDepreciationDataGridView.CellContentClick

    End Sub

    Private Sub ItemDepreciationDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ItemDepreciationDataGridView.DataError

    End Sub

    Private Sub ItemDepreciationDataGridView_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ItemDepreciationDataGridView.DoubleClick

        Call EditProc()

    End Sub

    ''' <summary>
    ''' Calls ControlState on DataGridView_SelectionChanged
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemDepreciationDataGridView_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ItemDepreciationDataGridView.SelectionChanged

        If Not curIndexChanged Then curIndex = Me.ItemDepreciationDataGridView.CurrentRow.Index
        Call NavigationItems()
        curIndexChanged = False
        Call ControlState()

    End Sub

    ''' <summary>
    ''' take action if a column is clicked for sorting: prepare for filtering
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemDepreciationDataGridView_Sorted(ByVal sender As Object, ByVal e As System.EventArgs) Handles ItemDepreciationDataGridView.Sorted

        Me.ItemDepreciationFilterByTextBox.Enabled = True
        Call ControlState()

    End Sub

    ''' <summary>
    ''' Handles MouseEventArgs of DataGridView
    ''' </summary>
    ''' <param name="Control"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MouseEventsHandler(ByVal Control As Object, ByVal e As System.Windows.Forms.MouseEventArgs)

        Select Case Control.Name
            Case "ItemDepreciationDataGridView"
                If e.Button = Windows.Forms.MouseButtons.Right Then
                    Dim hit As DataGridView.HitTestInfo = ItemDepreciationDataGridView.HitTest(e.X, e.Y)
                    If hit.Type = DataGridViewHitTestType.Cell Then
                        Dim clickedCell As DataGridViewCell
                        clickedCell = ItemDepreciationDataGridView.Rows(hit.RowIndex).Cells(hit.ColumnIndex)
                        'MessageBox.Show(clickedCell.ToString())
                        If Me.ItemDepreciationDataGridView.Rows(hit.RowIndex).Selected = True Then
                            'AdvancedDataGridView_SelectionChanged occurs: set the buttons enable/disable states
                            Me.dgvContextMenu.Show(Me.ItemDepreciationDataGridView,  New System.Drawing.Point(e.X, e.Y))
                        Else
                            If My.Computer.Keyboard.ShiftKeyDown Or My.Computer.Keyboard.CtrlKeyDown Then
                                Me.ItemDepreciationDataGridView.Rows(hit.RowIndex).Selected = True
                            Else
                                Me.ItemDepreciationDataGridView.ClearSelection()
                                Me.ItemDepreciationDataGridView.Rows(hit.RowIndex).Selected = True
                                'AdvancedDataGridView_SelectionChanged occurs: set the buttons enable/disable states
                            End If
                            Me.dgvContextMenu.Show(Me.ItemDepreciationDataGridView,  New System.Drawing.Point(e.X, e.Y))
                        End If

                    ElseIf hit.Type = DataGridViewHitTestType.ColumnHeader Then
                        'AdvancedDataGridView_SelectionChanged occurs: set the buttons enable/disable states
                        Me.colContextMenu.Show(Me.ItemDepreciationDataGridView,  New System.Drawing.Point(e.X, e.Y))
                    End If
                    'ElseIf e.Button = Windows.Forms.MouseButtons.Left Then
                    '    If allRows > 0 Then Me.ItemDepreciationFilterByTextBox.Enabled = True
                End If

                'Case "AddButton"

                '    Call OpenChildForm(ItemDepreciationDetail, "New", 0)

                'Case "EditButton", "EditDGVButton"

                '    Call EditProc()

                'Case "CloneButton", "CloneDGVButton"

                'Call OpenChildForm(ItemDepreciationDetail, "Clone", _
                '                   Me.ItemDepreciationDataGridView.CurrentRow.Cells(Me.dgvDepreciationIDTextBox.DisplayIndex).Value)

                'Case "RefreshButton", "RefreshDGVButton"

                 '   Call RefreshItemDepreciationList()

                'Case "DelButton", "DeleteDGVButton"

                '    selectRows = Me.ItemDepreciationDataGridView.SelectedRows.Count

                '    Dim result As DialogResult = MessageBox.Show("Do you want to delete the " & selectRows.ToString() & _
                '    " selected record(s)?", "Delete Records", MessageBoxButtons.YesNo, MessageBoxIcon.Question, _
                '    MessageBoxDefaultButton.Button2)
                '    If result = Windows.Forms.DialogResult.Yes Then

                '        For Each listRow As DataGridViewRow In Me.ItemDepreciationDataGridView.SelectedRows

                '            Dim myID As Integer = listRow.Cells(0).Value
                '            'MessageBox.Show("Row No : " & c.ToString & vbLf & "RowID : " & myID.ToString())
                '            Call DeleteRecord(myID)

                '        Next

                '    End If

                '    Call RefreshItemDepreciationList()

                'Case "ActivateButton", "ActivateDGVButton"
                '    'check in the Code Generator
                '    If Me.ActiveCheckBox.Checked = True Then
                '        Me.ItemDepreciationBindingSource.RemoveFilter()
                '    Else
                '        Me.ItemDepreciationBindingSource.Filter = "Active = True"
                '        Me.ItemDepreciationTableAdapter.Fill(Me.myDataSet.ItemDepreciation)
                '    End If

                'Case "RefreshDGVButton"

                 '   Call RefreshItemDepreciationList()

                'Case "EmailDGVButton"

                'Dim rptSQL As String = "SELECT [ItemDepreciation].[DepreciationID], (SELECT [ItemName] FROM [Items] WHERE [Items].[ItemID] = [ItemDepreciation].[ItemID]) As ItemID, [ItemDepreciation].[isLeased], [ItemDepreciation].[LeaseStartDate], [ItemDepreciation].[LeaseEndDate], [ItemDepreciation].[StartingBookValue], [ItemDepreciation].[AccumulatedDepreciation], [ItemDepreciation].[CurrentBookValue], [ItemDepreciation].[UsefulLife], [ItemDepreciation].[SalvageValue], [ItemDepreciation].[UsefulLifeUnits], [ItemDepreciation].[RemainingLife], (SELECT [DepreciationMethod] FROM [ItemDepreciationMethod] WHERE [ItemDepreciationMethod].[DepreciationMethodID] = [ItemDepreciation].[DepreciationMethodID]) As DepreciationMethodID, [ItemDepreciation].[Dated], [ItemDepreciation].[StartDate], [ItemDepreciation].[EndDate], (SELECT [Account] FROM [Account] WHERE [Account].[AccountID] = [ItemDepreciation].[DepreciationAccountID]) As DepreciationAccountID, [ItemDepreciation].[DepreciationRate], [ItemDepreciation].[DepreciationExpense], [ItemDepreciation].[myGuid], [ItemDepreciation].[LastUpdated] FROM ItemDepreciation INNER JOIN Items ON ItemDepreciation.ItemID = Items.ItemID INNER JOIN ItemDepreciationMethod ON ItemDepreciation.DepreciationMethodID = ItemDepreciationMethod.DepreciationMethodID INNER JOIN Account ON ItemDepreciation.DepreciationAccountID = Account.AccountID

                '    Call OpenChildForm(ItemReports, rptSQL, 0)

                'Case "PreviewDGVButton"

                'Dim rptSQL As String = String.EmptySELECT [ItemDepreciation].[DepreciationID], (SELECT [ItemName] FROM [Items] WHERE [Items].[ItemID] = [ItemDepreciation].[ItemID]) As ItemID, [ItemDepreciation].[isLeased], [ItemDepreciation].[LeaseStartDate], [ItemDepreciation].[LeaseEndDate], [ItemDepreciation].[StartingBookValue], [ItemDepreciation].[AccumulatedDepreciation], [ItemDepreciation].[CurrentBookValue], [ItemDepreciation].[UsefulLife], [ItemDepreciation].[SalvageValue], [ItemDepreciation].[UsefulLifeUnits], [ItemDepreciation].[RemainingLife], (SELECT [DepreciationMethod] FROM [ItemDepreciationMethod] WHERE [ItemDepreciationMethod].[DepreciationMethodID] = [ItemDepreciation].[DepreciationMethodID]) As DepreciationMethodID, [ItemDepreciation].[Dated], [ItemDepreciation].[StartDate], [ItemDepreciation].[EndDate], (SELECT [Account] FROM [Account] WHERE [Account].[AccountID] = [ItemDepreciation].[DepreciationAccountID]) As DepreciationAccountID, [ItemDepreciation].[DepreciationRate], [ItemDepreciation].[DepreciationExpense], [ItemDepreciation].[myGuid], [ItemDepreciation].[LastUpdated] FROM ItemDepreciation INNER JOIN Items ON ItemDepreciation.ItemID = Items.ItemID INNER JOIN ItemDepreciationMethod ON ItemDepreciation.DepreciationMethodID = ItemDepreciationMethod.DepreciationMethodID INNER JOIN Account ON ItemDepreciation.DepreciationAccountID = Account.AccountID


                '    Call OpenChildForm(ItemReports, rptSQL, 0)

                'Case "PrintDGVButton"

                'Dim rptSQL As String = String.EmptySELECT [ItemDepreciation].[DepreciationID], (SELECT [ItemName] FROM [Items] WHERE [Items].[ItemID] = [ItemDepreciation].[ItemID]) As ItemID, [ItemDepreciation].[isLeased], [ItemDepreciation].[LeaseStartDate], [ItemDepreciation].[LeaseEndDate], [ItemDepreciation].[StartingBookValue], [ItemDepreciation].[AccumulatedDepreciation], [ItemDepreciation].[CurrentBookValue], [ItemDepreciation].[UsefulLife], [ItemDepreciation].[SalvageValue], [ItemDepreciation].[UsefulLifeUnits], [ItemDepreciation].[RemainingLife], (SELECT [DepreciationMethod] FROM [ItemDepreciationMethod] WHERE [ItemDepreciationMethod].[DepreciationMethodID] = [ItemDepreciation].[DepreciationMethodID]) As DepreciationMethodID, [ItemDepreciation].[Dated], [ItemDepreciation].[StartDate], [ItemDepreciation].[EndDate], (SELECT [Account] FROM [Account] WHERE [Account].[AccountID] = [ItemDepreciation].[DepreciationAccountID]) As DepreciationAccountID, [ItemDepreciation].[DepreciationRate], [ItemDepreciation].[DepreciationExpense], [ItemDepreciation].[myGuid], [ItemDepreciation].[LastUpdated] FROM ItemDepreciation INNER JOIN Items ON ItemDepreciation.ItemID = Items.ItemID INNER JOIN ItemDepreciationMethod ON ItemDepreciation.DepreciationMethodID = ItemDepreciationMethod.DepreciationMethodID INNER JOIN Account ON ItemDepreciation.DepreciationAccountID = Account.AccountID

                '    Call OpenChildForm(ItemReports, rptSQL, 0)

                'Case "SelectAllDGVButton"

                '    Me.ItemDepreciationDataGridView.SelectAll()

        End Select

    End Sub

    ''' <summary>
    ''' Handles KeyBoardEvents
    ''' </summary>
    ''' <param name="Control"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub KeyBoardEventsHandler(ByVal Control As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        'Select Case Control
        '    Case "EditButton", "EditDGVbutton"
        '        Call EditProc()
        '    Case 2

        '    Case Else
        'End Select

    End Sub

#End Region

#Region "NavigationBarButtons"

    Private Sub ItemDepreciationFilterByComboBox_SelectedIndex(sender As System.Object, e As System.EventArgs) Handles ItemDepreciationFilterByComboBox.SelectedIndexChanged
        If Not frmShown Or frmClosing Then Exit Sub
        Me.ItemDepreciationFilterByTextBox.Clear()
        Me.ItemDepreciationFilterByTextBox.Enabled = (Me.ItemDepreciationFilterByComboBox.SelectedIndex > -1)
        Me.ItemDepreciationFilterByTextBox.Focus()
    End Sub

    ''' <summary>
    ''' Calls the FilterProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemDepreciationFilterByTextBox_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemDepreciationFilterByTextBox.Click

        Me.ItemDepreciationFilterByTextBox.Enabled = True
        Me.ItemDepreciationFilterByTextBox.SelectAll()

    End Sub

    ''' <summary>
    ''' Calls the FilterProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ItemDepreciationFilterByTextBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ItemDepreciationFilterByTextBox.TextChanged

        If Not frmShown Or frmClosing Then Exit Sub
        If Me.ItemDepreciationFilterByComboBox.SelectedIndex < 0 Then MsgBox("Select column to filter by first","Missing Column")
        If Me.ItemDepreciationFilterByComboBox.SelectedIndex >=0 Then Call FilterProc()

    End Sub

    ''' <summary>
    ''' Preview the entire list using CrystalReport
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PreviewNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewNavButton.Click


    End Sub

    ''' <summary>
    ''' Export list to Microsoft Excel
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ExcelNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExcelNavButton.Click


    End Sub

    ''' <summary>
    ''' Converts List to pdf and saves to selected location
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub pdfNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pdfNavButton.Click


    End Sub

    ''' <summary>
    ''' Email the entire List in pdf format
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmailNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailNavButton.Click


    End Sub

    ''' <summary>
    ''' Sends the entire List to connected default printer
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PrintNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintNavButton.Click


    End Sub

    ''' <summary>
    ''' Plays the StageVideo of the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub VideoNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VideoNavButton.Click

       

    End Sub

    ''' <summary>
    ''' Calls the help for the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub HelpNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HelpNavButton.Click

        HelpProvider.HelpNamespace = "CRUDHelp.chm"
        HelpProvider.SetHelpNavigator(Me, HelpNavigator.AssociateIndex)
        HelpProvider.SetHelpKeyword(Me, "Item Depreciation List")

    End Sub

#End Region

#Region "SidePanelButtons"

    ''' <summary>
    ''' Calls AddProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddProc()

    End Sub

    ''' <summary>
    ''' Calls EditProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        Call EditProc()

    End Sub

    ''' <summary>
    ''' TODO: Complete this code to save after and Inline Edit
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub InlineEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InlineEditButton.Click

    End Sub

    ''' <summary>
    ''' Calls CloneProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        Call CloneProc()

    End Sub

    ''' <summary>
    ''' Refreshes the items in the list
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RefreshButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshButton.Click

        Call RefreshItemDepreciationList()

    End Sub

    ''' <summary>
    ''' Calls PreviewProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PreviewItemButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewItemButton.Click


    End Sub

    ''' <summary>
    ''' Calls ActivateProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ActivateButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivateButton.Click

        Call ActivateProc()

    End Sub

    ''' <summary>
    ''' Calls DeleteProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        Call DeleteProc()

    End Sub

#End Region

#Region "dgvContextMenuButtons"

    ''' <summary>
    ''' Calls RefreshList procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RefreshDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshDGVButton.Click

        Call RefreshItemDepreciationList()

    End Sub

    ''' <summary>
    ''' Select all rows of the grid
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SelectAllDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectAllDGVButton.Click

        Me.ItemDepreciationDataGridView.SelectAll()

    End Sub

    ''' <summary>
    ''' Calls AddProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AddNewItemToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddDGVButton.Click

        Call AddProc()

    End Sub

    ''' <summary>
    ''' Calls EditProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EditDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditDGVButton.Click

        Call EditProc()

    End Sub

    ''' <summary>
    ''' Calls CloneProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CloneDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneDGVButton.Click

        Call CloneProc()

    End Sub

    ''' <summary>
    ''' Calls DeleteProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DeleteDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteDGVButton.Click

        Call DeleteProc()

    End Sub

    ''' <summary>
    ''' Calls PreviewProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PreviewDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewDGVButton.Click


    End Sub

    ''' <summary>
    ''' Calls pdfProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PdfDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PdfDGVButton.Click


    End Sub

    ''' <summary>
    ''' Calls EmailProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmailDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailDGVButton.Click


    End Sub

    ''' <summary>
    ''' Calls PrintProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PrintDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintDGVButton.Click


    End Sub

    ''' <summary>
    ''' Calls ActivateProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ActivateDGVButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivateDGVButton.Click

        Call ActivateProc()

    End Sub

    'Private Sub ViewChildren()


    'End Sub

    'Private Sub AddChild()


    'End Sub

#End Region

#Region "colContextMenuButtons"

    ''' <summary>
    ''' Sorts the List by the selected Column
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SortDGVColButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SortDGVColButton.Click

    End Sub

    ''' <summary>
    ''' Groups the List by the Selected Column
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub GroupDGVColButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupDGVColButton.Click

    End Sub

    ''' <summary>
    ''' Hides the selected Column
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub HideDGVColButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HideDGVColButton.Click

    End Sub

    ''' <summary>
    ''' Unhides/Shows hiden columns
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ShowDGVColButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ShowDGVColButton.Click

    End Sub

    ''' <summary>
    ''' Locks the selected column from hiding and scrolling horizontally
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub LockDGVColButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LockDGVColButton.Click

    End Sub

    ''' <summary>
    ''' Removes Lock, Group, Hiding and returns to default Sorting
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RestoreDGVColButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RestoreDGVColButton.Click

    End Sub

#End Region

#Region "ButtonsProceduresCollection"

    ''' <summary>
    ''' Adds a new item to the list
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub AddProc()
        Call OpenChildForm(ItemDepreciationDetail)

    End Sub

    ''' <summary>
    ''' Edit selected item
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EditProc()

    End Sub

    ''' <summary>
    ''' Clone the selected item
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CloneProc()


    End Sub

    ''' <summary>
    ''' Delete the selected item(s)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub DeleteProc()

        'Dim myTable As String = String.Empty
        'For Each c As IComponent In Me.components.Components
        '    If TypeOf (c) Is BindingSource Then
        '        myTable = DirectCast(c, BindingSource).DataMember
        '        Exit For
        '    End If
        'Next
        'Call DeleteRecordMessage()
        For Each listRow As DataGridViewRow In Me.ItemDepreciationDataGridView.SelectedRows
            Dim myID As Integer = listRow.Cells(0).Value
            Call DeleteRecordSQL("ItemDepreciation", "DepreciationID = " & 0)
        Next

        Call RefreshItemDepreciationList()

    End Sub

    ''' <summary>
    ''' Print preview currently selected item
    ''' </summary>
    ''' <remarks></remarks>


    ''' <summary>
    ''' Converts the record to pdf and sends to set email
    ''' </summary>
    ''' <remarks></remarks>

    ''' <summary>
    ''' Converts Selected record to pdf and saves in selected location
    ''' </summary>
    ''' <remarks></remarks>

    ''' <summary>
    ''' Sends selected record to default printer using CrystalReports
    ''' </summary>
    ''' <remarks></remarks>

    ''' <summary>
    ''' Cuts the selected text to ClipBoard
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CutProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Cut()

    End Sub

    ''' <summary>
    ''' Copies the selected text to ClipBoard
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CopyProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Copy()

    End Sub

    ''' <summary>
    ''' Pastes the selected text to Active TextBox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub PasteProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Paste()

    End Sub

    ''' <summary>
    ''' Reverts the last edit procedure (Cut, Paste)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub UndoProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Undo()

    End Sub

    ''' <summary>
    ''' Activates the selected record if Inactive
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ActivateProc()

    End Sub

    ''' <summary>
    ''' Filters the List based on the Selected Sorting Column
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FilterProc()

        Dim r As Integer = 0
        Dim s As Integer = 0
        Dim myGrid = Me.ItemDepreciationDataGridView

        If Me.ItemDepreciationFilterByTextBox.Text.Trim.Length > 0 Then

            Dim Col As Integer = 0

            For Each ch As DataGridViewColumn In myGrid.Columns
                If ch.Visible Then
                    If ch.HeaderText = Me.ItemDepreciationFilterByComboBox.Text Then
                        Col = ch.DisplayIndex
                        Exit For
                    End If
                End If
            Next

            If Col = 0 Then
                Beep()
                mainMDI.StatusLabel.ForeColor = Color.Red
                mainMDI.StatusLabel.Text = "No matching column set for filter"
                Exit Sub
            End If

            'hide the rows that do not contain the value typed
            mainMDI.StatusLabel.ForeColor = Color.Black
            mainMDI.StatusLabel.Text = "Searching..."
            For Each row As DataGridViewRow In myGrid.Rows

                'make all rows visible first
                row.Visible = True

                Dim val As String = String.Empty
                If Not IsNothing(myGrid(Col, r).Value) Then val = myGrid(Col, r).Value.ToString.Trim

                If String.IsNullOrEmpty(val) Then
                    row.Visible = False
                Else

                    If UCase(val).Contains(UCase(Me.ItemDepreciationFilterByTextBox.Text.Trim)) Then
                        row.Visible = True
                        row.Cells("dgvSNoItemDepreciation").Value = s + 1
                        s += 1
                    Else
                        row.Visible = False
                    End If
                End If
                r += 1
            Next

            Me.ItemDepreciationBindingNavigatorCountItem.Text = s & " records(s)"
            Exit Sub

        Else
            For Each row As DataGridViewRow In myGrid.Rows
                row.Visible = True
            Next
        End If

    End Sub

    Private Sub SaveInLine()

    End Sub

#End Region

End Class
