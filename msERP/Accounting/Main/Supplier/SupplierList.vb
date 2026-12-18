
Public Class SupplierList

    Dim dSupplierID As Integer = 0
    Dim dTitleID As Integer = 0
    Dim dAPAcID As Integer = 0

    Private Sub SupplierList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub SupplierList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isSupplier = True"

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        Me.dSupplierID = Me.ProviderDataGridProviderID.DisplayIndex
        Me.dAPAcID = Me.ProviderDataGridAPID.DisplayIndex
        Me.dTitleID = Me.ProviderDataGridTitleID.DisplayIndex

        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.EmployeeBindingSource.Sort = "CompanyName ASC"
    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddSupplier()
        Call RefreshSupplierList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.ProviderDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ProviderDataGridView.CurrentRow.Cells(dSupplierID).Value
            Dim MyTitleID As Integer = Me.ProviderDataGridView.CurrentRow.Cells(dTitleID).Value
            Dim MyAPActID As Integer = Me.ProviderDataGridView.CurrentRow.Cells(dAPAcID).Value

            Call EditSupplier(MyID, MyTitleID, MyAPActID)
            Call RefreshSupplierList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.ProviderDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ProviderDataGridView.CurrentRow.Cells(dSupplierID).Value
            Dim MyTitleID As Integer = Me.ProviderDataGridView.CurrentRow.Cells(dTitleID).Value
            Dim MyAPActID As Integer = Me.ProviderDataGridView.CurrentRow.Cells(dAPAcID).Value

            Call CloneSupplier(MyID, MyTitleID, MyAPActID)
            Call RefreshSupplierList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.ProviderDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ProviderDataGridView.CurrentRow.Cells(0).Value

            Call DeleteSupplier(MyID)
            Call RefreshSupplierList()

        End If

    End Sub

    Private Sub ManageButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ManageButton.Click

        If Me.ProviderDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ProviderDataGridView.CurrentRow.Cells(0).Value
            Dim myAcID As Integer = 0

            If Me.ProviderDataGridView.CurrentRow.Cells(dAPAcID).Value.ToString() <> "" Then

                myAcID = Me.ProviderDataGridView.CurrentRow.Cells(dAPAcID).Value

            End If

            Call ManageSupplier(MyID, myAcID)
            Call RefreshSupplierList()

        End If

    End Sub

    Private Sub ProviderDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ProviderDataGridView.CellContentClick

    End Sub

    Private Sub ProviderDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ProviderDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class