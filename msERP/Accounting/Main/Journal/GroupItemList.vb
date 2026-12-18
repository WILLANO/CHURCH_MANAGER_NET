Public Class GroupItemList

    Dim _groupID As Integer

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property GroupID() As Integer
        Get
            Return _groupID
        End Get
        Set(ByVal value As Integer)
            _groupID = value
        End Set
    End Property

#Region "Declarations"

    Dim dItem As Integer
    Dim dQuan As Integer
    Dim dPrice As Integer
    Dim dAmount As Integer
    Dim dTax As Integer
    Dim dTaxAmt As Integer

#End Region

    Private Sub GroupItemList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dItem = Me.ItemGroupDataGridItemInGroupID.DisplayIndex
        dQuan = Me.ItemGroupDataGridQuantity.DisplayIndex
        dPrice = Me.ItemGroupDataGridPrice.DisplayIndex
        dAmount = Me.ItemGroupDataGridAmount.DisplayIndex
        dTax = Me.ItemGroupDataGridTax.DisplayIndex
        dTaxAmt = Me.ItemGroupDataGridTotalTaxAmt.DisplayIndex

        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)

        With Me.ItemGroupBindingSource
            .DataSource = Me.MyDataSet
            .DataMember = "ItemGroup"
            .Filter = "GroupID = " & _groupID.ToString()
            .ResetBindings(True)
        End With

        Call CalculateTotals()

        Dim myRow As MainDataSet.ItemsRow
        myRow = Me.MyDataSet.Items.FindByItemID(_groupID)
        If myRow Is Nothing Then
        Else
            Me.Text = "Group Items (" & myRow.ItemName & ")"
        End If
    End Sub

    Private Sub CalculateTotals()

        Dim rowCount As Integer = Me.ItemGroupDataGridView.RowCount
        Dim i As Integer = 0

        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)

        Do While i < rowCount

            If Me.ItemGroupDataGridView(dTax, i).Value Is Nothing Or Me.ItemGroupDataGridView(dTax, i).Value Is DBNull.Value Then
                Me.ItemGroupDataGridView(dTax, i).Value = 1
            End If

            Dim ItemID As Integer = Me.ItemGroupDataGridView(dItem, i).Value
            Dim ItemRow As MainDataSet.ItemsRow
            ItemRow = Me.MyDataSet.Items.FindByItemID(ItemID)
            Dim Price As Double = ItemRow.SalePrice
            Me.ItemGroupDataGridView(dPrice, i).Value = Price

            Dim Quan As Double = Me.ItemGroupDataGridView(dQuan, i).Value
            Dim TaxID As Integer = Me.ItemGroupDataGridView(dTax, i).Value
            Dim Total As Double = Price * Quan
            Dim TaxAmt As Double = 0.0
            Dim TaxRate As Double = 0.0

            'Get the Tax Rate
            Dim MyRow As MainDataSet.TaxCodeRow
            MyRow = Me.MyDataSet.TaxCode.FindByTaxID(TaxID)
            If MyRow.Rate > 0 Then
                TaxRate = MyRow.Rate / 100
            End If

            TaxAmt = TaxRate * Total
            Me.ItemGroupDataGridView(dAmount, i).Value = Total
            Me.ItemGroupDataGridView(dTaxAmt, i).Value = TaxAmt

            i += 1
        Loop

    End Sub

    Private Sub ItemGroupDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemGroupDataGridView.CellContentClick

    End Sub

    Private Sub ItemGroupDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ItemGroupDataGridView.DataError

    End Sub

End Class