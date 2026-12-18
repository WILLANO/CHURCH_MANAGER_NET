Public Class SalesDialog

#Region "Declarations"

    Dim MyID As Integer
    Dim IsNew As Boolean = False
    Dim Isclone As Boolean = False
    Dim _ProductID As Integer
    Dim _DetailsID As Integer
    Dim _SalesPersonID As Integer
    Dim _SalesStatusID As Integer
    Dim _RegionsID As Integer
    Dim _CustomerID As Integer

    Dim dProductID As Integer = 0
    Dim dDetailsID As Integer = 0
    Dim dSalesID As Integer = 0
    Dim dQuan As Integer = 0
    Dim dTotalAmnt As Integer = 0
    Dim dUnitprice As Integer = 0
    Dim dEdited As Integer = 0
    Dim dComm As Integer = 0
    Dim FormLoadTest As Boolean = False
    Dim i As Integer = 0


    Dim CusCnt As Integer = 0
    Dim StatCnt As Integer = 0
    Dim PersCnt As Integer = 0
    Dim RegCnt As Integer = 0

    Public ValCusID As Integer = 0
    Public ValStatID As Integer = 0
    Public ValPersID As Integer = 0
    Public ValRegID As Integer = 0
    Dim RowsAffected As Integer
    Dim SalesRow As MainDataset.SalesRow

    ' Grid Declarations
    Dim gr As Integer = 0
    Dim gc As Integer = 0
    Dim GridArray(c, r)
    Dim r As Integer = 0
    Dim c As Integer = 0
    Dim maxR As Integer = 0
    Dim maxC As Integer = 0
    Dim dg As New DataGridView

    Public SalTotal As Double = 0.0
    Public CommTotal As Double = 0.0
    Dim Total As Double = 0.0

#End Region

#Region "Property Settings"

    Public Property SalesID() As Integer
        Get
            Return MyID
        End Get

        Set(ByVal value As Integer)

            MyID = value

        End Set

    End Property

    Public Property DetailsID() As Integer

        Get
            Return _DetailsID

        End Get
        Set(ByVal value As Integer)

            _DetailsID = value

        End Set
    End Property
    Public Property ProductID() As Integer

        Get
            Return _ProductID

        End Get
        Set(ByVal value As Integer)

            _ProductID = value


        End Set
    End Property

    Public Property RegionsID() As Integer
        Get
            Return _RegionsID
        End Get
        Set(ByVal value As Integer)

            _RegionsID = value

        End Set
    End Property

    Public Property SalesPersonID() As Integer
        Get
            Return _SalesPersonID
        End Get
        Set(ByVal value As Integer)

            _SalesPersonID = value

        End Set
    End Property

    Public Property CustomerID() As Integer
        Get
            Return _CustomerID
        End Get
        Set(ByVal value As Integer)

            _CustomerID = value

        End Set
    End Property

    Public Property SalesStatusID() As Integer
        Get
            Return _SalesStatusID
        End Get
        Set(ByVal value As Integer)

            _SalesStatusID = value

        End Set
    End Property

    Public Property DataSource() As MainDataset

        Get
            Return MyDataset

        End Get
        Set(ByVal value As MainDataset)

            MyDataset = value

        End Set

    End Property

#End Region

    Private Sub SalesDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub SalesDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Call TotalCalculate()

    End Sub

    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalesDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CommissionsTableAdapter.Fill(Me.MyDataset.Commissions)

        dSalesID = Me.SalesDetailsDataGridSalesID.DisplayIndex
        dProductID = Me.SalesDetailsDataGridProductID.DisplayIndex
        dDetailsID = Me.SalesDetailsDataGridDetailsID.DisplayIndex
        dQuan = Me.SalesDetailsDataGridQuantity.DisplayIndex
        dTotalAmnt = Me.SalesDetailsDataGridTotalAmount.DisplayIndex
        dUnitprice = Me.SalesDetailsDataGridUnitPrice.DisplayIndex
        dEdited = Me.SalesDetailsDataGridLastUpdated.DisplayIndex
        dComm = Me.SalesDetailsDataGridCommission.DisplayIndex

        Me.ProductTableAdapter.Fill(Me.MyDataset.Product)
        Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)
        Me.SalesStatusTableAdapter.Fill(Me.MyDataset.SalesStatus)
        Me.CustomerTableAdapter.Fill(Me.MyDataset.Customer)
        Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)
        Me.ProductCommissionTableAdapter.Fill(Me.MyDataset.ProductCommission)


        If SalesID > 0 Then

            'IsNew = False
            Me.SalesDetailsBindingSource.Filter = "SalesID = " & MyID

            Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)
            Me.SalesDetailsTableAdapter.Fill(Me.MyDataset.SalesDetails)


            With SalesBindingSource
                .Filter = "SalesID = " & MyID
                .ResetBindings(True)
            End With

        Else
            Me.SalesStatusIDComboBox.SelectedIndex = -1
            Me.SalesStatusIDComboBox.Text = "-Select Status-"
        End If

        Call LoadSalesPersonList()
        Call LoadCustomerList()
        Call LoadSalesRegionList()

        FormLoadTest = True

    End Sub

#Region "Load Lists"

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentSalesPersonID() As Integer

        If Me.SalesPersonIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.SalesPersonIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadSalesPersonList()

        Dim item As ListItem 'this is a class file
        PersCnt = 0

        Dim myRow As MainDataset.SalesPersonRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)

            Me.SalesPersonIDComboBox.Items.Clear()
            Me.SalesPersonIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.SalesPerson

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.Surname.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Surname.Trim & " " & myRow.FirstName.Trim, myRow.SalesPersonID)

                    PersCnt += 1

                    If myRow.SalesPersonID = _SalesPersonID Then
                        selIndex = PersCnt
                    End If


                    Me.SalesPersonIDComboBox.Items.Add(item)

                End If

            Next

            Me.SalesPersonIDComboBox.Items.Add("   - - -   ")
            Me.SalesPersonIDComboBox.Items.Add("Add Sales Person...")
            Me.SalesPersonIDComboBox.EndUpdate()

            If _SalesPersonID > 0 Then

                Me.SalesPersonIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.SalesPersonIDComboBox.SelectedIndex = -1
                Me.SalesPersonIDComboBox.Text = "-Select Sales Person-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Sales Person", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentCustomerID() As Integer

        If Me.CustomerIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.CustomerIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadCustomerList()

        Dim item As ListItem 'this is a class file
        CusCnt = 0

        Dim myRow As MainDataset.CustomerRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.CustomerTableAdapter.Fill(Me.MyDataset.Customer)

            Me.CustomerIDComboBox.Items.Clear()
            Me.CustomerIDComboBox.BeginUpdate()

            Dim CusIndex As Integer = 0

            For Each myRow In Me.MyDataset.Customer

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.Surname.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Surname.Trim & " " & myRow.FirstName.Trim, myRow.CustomerID)

                    CusCnt += 1

                    If myRow.CustomerID = _CustomerID Then
                        CusIndex = CusCnt
                    End If


                    Me.CustomerIDComboBox.Items.Add(item)

                End If

            Next

            Me.CustomerIDComboBox.Items.Add("   - - -   ")
            Me.CustomerIDComboBox.Items.Add("Add Customer...")
            Me.CustomerIDComboBox.EndUpdate()

            If _CustomerID > 0 Then

                Me.CustomerIDComboBox.SelectedIndex = CusIndex - 1

            Else
                Me.CustomerIDComboBox.SelectedIndex = -1
                Me.CustomerIDComboBox.Text = "-Select Customer-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Customer", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentRegionsID() As Integer

        If Me.RegionsIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.RegionsIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadSalesRegionList()

        Dim item As ListItem 'this is a class file
        RegCnt = 0

        Dim myRow As MainDataset.SalesRegionsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)

            Me.RegionsIDComboBox.Items.Clear()
            Me.RegionsIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.SalesRegions

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.RegionName.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.RegionName.Trim, myRow.RegionsID)

                    RegCnt += 1

                    If myRow.RegionsID = _RegionsID Then
                        selIndex = RegCnt
                    End If


                    Me.RegionsIDComboBox.Items.Add(item)

                End If

            Next

            Me.RegionsIDComboBox.Items.Add("   - - -   ")
            Me.RegionsIDComboBox.Items.Add("Add Region...")
            Me.RegionsIDComboBox.EndUpdate()

            If _RegionsID > 0 Then

                Me.RegionsIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.RegionsIDComboBox.SelectedIndex = -1
                Me.RegionsIDComboBox.Text = "-Select Region-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Region", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


#End Region

#Region "Combo Boxes"

    Private Sub SalesPersonIDComboBox_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesPersonIDComboBox.SelectedIndexChanged


        If Me.SalesPersonIDComboBox.SelectedIndex = PersCnt Then

            Me.SalesPersonIDComboBox.SelectedIndex = -1
            Me.SalesPersonIDComboBox.Text = "-Select Sales Person-"

        ElseIf Me.SalesPersonIDComboBox.SelectedIndex = PersCnt + 1 Then

            Call AddMessage()

            Dim frm As New SalesPersonDialog

            With frm

                .DataSource = .MyDataset
                .SalesPersonID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadSalesPersonList()

        End If


    End Sub

    Private Sub CustomerIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerIDComboBox.SelectedIndexChanged

        If Me.CustomerIDComboBox.SelectedIndex = CusCnt Then

            Me.CustomerIDComboBox.SelectedIndex = -1
            Me.CustomerIDComboBox.Text = "-Select Customer-"

        ElseIf Me.CustomerIDComboBox.SelectedIndex = CusCnt + 1 Then

            Call AddMessage()

            Dim frm As New MemberDialog

            With frm

                .DataSource = .MyDataset
                .CustomerID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadCustomerList()

        End If

    End Sub

    Private Sub RegionsIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegionsIDComboBox.SelectedIndexChanged

        If Me.RegionsIDComboBox.SelectedIndex = RegCnt Then

            Me.RegionsIDComboBox.SelectedIndex = -1
            Me.RegionsIDComboBox.Text = "-Select Region-"

        ElseIf Me.RegionsIDComboBox.SelectedIndex = RegCnt + 1 Then

            Call AddMessage()

            Dim frm As New SalesRegionDialog

            With frm

                .DataSource = .MyDataset
                .RegionsID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadSalesRegionList()

        End If
    End Sub

#End Region

#Region "Edit Buttons"

    Private Sub SalesPersonEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesPersonEditButton.Click

        If Me.SalesPersonIDComboBox.SelectedIndex = -1 Then

            Call NoRecordMessage()

        Else

            Dim MyID As Integer = GetCurrentSalesPersonID()
            Me.SalesPersonID = MyID

            Dim MyRow As MainDataset.SalesPersonRow
            MyRow = MyDataset.SalesPerson.FindBySalesPersonID(MyID)
            'MyTax = MyRow.TaxID

            Call EditRecordMessage()

            Dim frm As New SalesPersonDialog

            With frm

                .DataSource = .MyDataset
                .SalesPersonID = MyID
                '.TaxID = MyTax
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadSalesPersonList()

        End If

    End Sub

    Private Sub CustomerEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerEditButton.Click

        If Me.CustomerIDComboBox.SelectedIndex = -1 Then

            Call NoRecordMessage()

        Else

            Dim MyID As Integer = GetCurrentCustomerID()
            Me.CustomerID = MyID

            Dim MyRow As MainDataset.CustomerRow
            MyRow = MyDataset.Customer.FindByCustomerID(MyID)
            'MyTax = MyRow.TaxID

            Call EditRecordMessage()

            Dim frm As New MemberDialog

            With frm

                .DataSource = .MyDataset
                .CustomerID = MyID
                '.TaxID = MyTax
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadCustomerList()

        End If
    End Sub

    Private Sub RegionEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegionEditButton.Click

        If Me.RegionsIDComboBox.SelectedIndex = -1 Then

            Call NoRecordMessage()

        Else

            Dim MyID As Integer = GetCurrentRegionsID()
            Me.RegionsID = MyID

            Dim MyRow As MainDataset.SalesRegionsRow
            MyRow = MyDataset.SalesRegions.FindByRegionsID(MyID)
            'MyTax = MyRow.TaxID

            Call EditRecordMessage()

            Dim frm As New SalesRegionDialog

            With frm

                .DataSource = .MyDataset
                .RegionsID = MyID
                '.TaxID = MyTax
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadSalesRegionList()

        End If
    End Sub

#End Region

    ''' <summary>
    ''' Procedure to Get the current IDs of the combo boxes
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetCurrentIDs()

        If Me.CustomerIDComboBox.SelectedIndex > -1 And Me.CustomerIDComboBox.SelectedIndex < CusCnt Then
            ValCusID = GetCurrentCustomerID()
        End If

        If Me.SalesPersonIDComboBox.SelectedIndex > -1 And Me.SalesPersonIDComboBox.SelectedIndex < PersCnt Then
            ValPersID = GetCurrentSalesPersonID()
        End If

        If Me.RegionsIDComboBox.SelectedIndex > -1 And Me.RegionsIDComboBox.SelectedIndex < RegCnt Then
            ValRegID = GetCurrentRegionsID()
        End If


    End Sub

    ''' <summary>
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click


        Call GetCurrentIDs()
        If CloneCheckBox.Checked = True Then Isclone = True

        Call SaveSalesGrid(MyID, Isclone, IsNew)

    End Sub

    ''' <summary>
    ''' Closes the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult
        Result = MessageBox.Show("Are you sure you want to close this form", "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        Else

        End If

    End Sub

    Private Sub SalesDetailsDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles SalesDetailsDataGridView.CellBeginEdit

        Me.SalesDetailsDataGridView.CurrentRow.Cells(dEdited).Value = Date.Now()
        Me.SalesDetailsDataGridView.CurrentRow.Cells(dSalesID).Value = MyID

    End Sub

    Private Sub SalesDetailsDataGridView_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles SalesDetailsDataGridView.CellEndEdit



    End Sub

    Private Sub SalesDetailsDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles SalesDetailsDataGridView.CellEnter

        Call TotalCalculate()

        If Me.SalesDetailsDataGridView.RowCount - 1 > 0 Then

            If Me.SalesDetailsDataGridView.CurrentRow.Cells(dProductID).Value Is DBNull.Value Then
                Exit Sub
            End If
            If Me.SalesDetailsDataGridView.CurrentRow.Cells(dQuan).Value Is DBNull.Value Then
                Exit Sub
            End If
            If Me.SalesDetailsDataGridView.CurrentRow.Cells(dTotalAmnt).Value Is DBNull.Value Then
                Exit Sub
            End If

            Dim MyProd As Integer = Me.SalesDetailsDataGridView.CurrentRow.Cells(dProductID).Value
            Call CommissionCalculate(MyProd)


        End If

    End Sub

    Private Sub SalesDetailsDataGridView_CellValueChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles SalesDetailsDataGridView.CellValueChanged

    End Sub

    Private Sub SalesDetailsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles SalesDetailsDataGridView.DataError

    End Sub

    ''' <summary>
    ''' Procedure to calculate the total sales
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub TotalCalculate()

        CommTotal = 0.0
        SalTotal = 0.0

        Me.TotalAmountTextBox.Text = 0.0
        Me.CommissionTextBox.Text = 0.0
        'Declare required variables
        Dim RowDetail As Integer = Me.SalesDetailsDataGridView.RowCount - 1
        Dim i As Integer = 0

        'Loop the  Grid
        i = 0
        Do While i < RowDetail

            If Me.SalesDetailsDataGridView(dUnitprice, i).Value Is Nothing Or Me.SalesDetailsDataGridView(dUnitprice, i).Value Is DBNull.Value Then
                Me.SalesDetailsDataGridView(dUnitprice, i).Value = 0.0
            End If

            If Me.SalesDetailsDataGridView(dQuan, i).Value Is Nothing Or Me.SalesDetailsDataGridView(dQuan, i).Value Is DBNull.Value Then
                Me.SalesDetailsDataGridView(dQuan, i).Value = 0.0
            End If

            If Me.SalesDetailsDataGridView(dTotalAmnt, i).Value Is Nothing Or Me.SalesDetailsDataGridView(dTotalAmnt, i).Value Is DBNull.Value Then
                Me.SalesDetailsDataGridView(dTotalAmnt, i).Value = 0.0
            End If
            If Me.SalesDetailsDataGridView(dComm, i).Value Is Nothing Or Me.SalesDetailsDataGridView(dComm, i).Value Is DBNull.Value Then
                Me.SalesDetailsDataGridView(dComm, i).Value = 0.0
            End If

            Dim Quan As Double = Me.SalesDetailsDataGridView(dQuan, i).Value
            Dim Price As Double = Me.SalesDetailsDataGridView(dUnitprice, i).Value
            Dim TCost As Double = Quan * Price

            Me.SalesDetailsDataGridView(dTotalAmnt, i).Value = TCost

            SalTotal += Me.SalesDetailsDataGridView(dTotalAmnt, i).Value
            CommTotal += Me.SalesDetailsDataGridView(dComm, i).Value
            i += 1
        Loop

        i = 0

        Me.TotalAmountTextBox.Text = SalTotal
        Me.CommissionTextBox.Text = CommTotal
    End Sub

    Private Sub CommissionCalculate(ByVal ProductID As Integer)


        Dim Quan As Double = Me.SalesDetailsDataGridView.CurrentRow.Cells(dQuan).Value
        Dim Amnt As Double = Me.SalesDetailsDataGridView.CurrentRow.Cells(dTotalAmnt).Value
        Dim Comm As Double = 0.0
        Dim ComRate As Integer = 0
        Dim rowNo As Integer = 0
        Dim NoOfRows As Integer = 0

        Dim MyRow As MainDataset.ProductCommissionRow
        Me.ProductCommissionTableAdapter.Fill(Me.MyDataset.ProductCommission)
        Dim MyArray As Array = Me.MyDataset.ProductCommission.Select("ProductID = " & ProductID)
        NoOfRows = MyArray.Length - 1


        For Each MyRow In MyArray

            With MyRow

                If Quan > .SalesQuantity Then
                    ComRate = .SalesCommission
                    Exit For
                ElseIf Quan <= .SalesQuantity AndAlso rowNo = NoOfRows Then
                    ComRate = .SalesCommission
                End If

            End With



            rowNo += 1

        Next

        Comm = (ComRate / 100) * Amnt
        If Comm > 0 Then
            Me.SalesDetailsDataGridView.CurrentRow.Cells(dComm).Value = Comm
        End If


    End Sub

    Private Sub SalesDetailsDataGridView_RowLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles SalesDetailsDataGridView.RowLeave

        '  Call CommissionCalculate(ProductID)

    End Sub

    Private Sub SalesStatusIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesStatusIDComboBox.SelectedIndexChanged

        If Me.SalesStatusIDComboBox.SelectedValue = 1 Then

            Me.DateOfSaleLabel.Text = "Visit Date:"
            Me.PercentageLabel.Visible = True
            Me.CommentsLabel.Visible = True
            Me.CommentsTextBox.Visible = True
            Me.PercentageTextBox.Visible = True
            Me.SalesStatusIDLabel.Visible = True
            Me.SalesStatusIDComboBox.Visible = True

        ElseIf Me.SalesStatusIDComboBox.SelectedValue = 2 Then

            Me.DateOfSaleLabel.Text = "Date of Sale:"
            Me.PercentageLabel.Visible = False
            Me.CommentsLabel.Visible = False
            Me.CommentsTextBox.Visible = False
            Me.PercentageTextBox.Visible = False
            Me.SalesStatusIDLabel.Visible = False
            Me.SalesStatusIDComboBox.Visible = False
        Else


        End If

    End Sub

    Private Sub SalesDetailsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles SalesDetailsDataGridView.CellContentClick

    End Sub
End Class