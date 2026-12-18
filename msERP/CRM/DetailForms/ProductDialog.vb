Public Class ProductDialog

    Dim MyID As Integer
    Dim IsNew As Boolean = False
    Dim Isclone As Boolean = False
    Dim dProductID As Integer
    Dim dQuan As Integer
    Dim dEdited As Integer
    Dim i As Integer = 0
    Dim SalQuan As Boolean = True



#Region "Property Settings"

    Public Property ProductID() As Integer
        Get
            Return MyID

        End Get

        Set(ByVal value As Integer)

            MyID = value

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

    Private Sub ProductDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub


    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ProductDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dProductID = Me.ProductCommissionDataGridProductID.DisplayIndex
        dEdited = Me.ProductCommissionDataGridLastUpdated.DisplayIndex
        dQuan = Me.ProductCommissionDataGridSalesQuantity.DisplayIndex

        Me.ProductCommissionTableAdapter.Fill(Me.MyDataset.ProductCommission)
        Me.ProductCommissionBindingSource.Filter = "ProductID = " & MyID
        If ProductID > 0 Then

            Me.ProductTableAdapter.Fill(Me.MyDataset.Product)

            With ProductBindingSource
                .Filter = "ProductID = " & MyID
                .DataMember = "Product"
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If SalQuan = False Then
            System.Console.Beep()

        Else
            If CloneCheckBox.Checked = True Then Isclone = True

            Call SaveProductGrid(MyID, Isclone, IsNew)
        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Dim Result As DialogResult

        Result = MessageBox.Show("Are you Sure you want to close this form", "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        Else

        End If
    End Sub

    Private Sub ProductCommissionDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles ProductCommissionDataGridView.CellBeginEdit

        Me.ProductCommissionDataGridView.CurrentRow.Cells(dProductID).Value = MyID
        Me.ProductCommissionDataGridView.CurrentRow.Cells(dEdited).Value = Date.Now()

    End Sub

    Private Sub CheckValues()

        SalQuan = True
        Dim j As Integer = 0
        Dim RowCount As Integer = Me.ProductCommissionDataGridView.RowCount - 1
        Do While j < RowCount
            Dim PrevQuan As Double = 0
            Dim CurrQuan As Double = 0
            If j = 0 Then 'No row above the current row
            Else
                CurrQuan = Me.ProductCommissionDataGridView(dQuan, j).Value
                PrevQuan = Me.ProductCommissionDataGridView(dQuan, j - 1).Value

                If CurrQuan > PrevQuan Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Quantity should be less than previous (" & "Row No: " & j + 1 & ")"
                    SalQuan = False
                    Exit Do
                    Exit Sub
                End If
            End If
            'Increament J
            j += 1
        Loop

    End Sub

    Private Sub ProductCommissionDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ProductCommissionDataGridView.CellContentClick


    End Sub

    Private Sub ProductCommissionDataGridView_RowLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ProductCommissionDataGridView.RowLeave
        Call CheckValues()
    End Sub
End Class