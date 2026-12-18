
Public Class CustomerList

    Dim dCustomerID As Integer = 0
    Dim dTitleID As Integer = 0
    Dim dAcID As Integer = 0

    Private Sub CustomerList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub CustomerList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CustomerBindingSource.Filter = "isCustomer = True" 'And Reserved = False"

        Me.dCustomerID = Me.CustomerDataGridCustomerID.DisplayIndex
        Me.dTitleID = Me.CustomerDataGridTitleID.DisplayIndex
        Me.dAcID = Me.CustomerDataGridAcRecievableID.DisplayIndex

        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddCustomer()
        Call RefreshCustomerList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyTitleID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dTitleID).Value
            Dim MyActID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value

            Call EditCustomer(MyID, MyTitleID, MyActID)
            Call RefreshCustomerList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyTitleID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dTitleID).Value
            Dim MyActID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value

            Call CloneCustomer(MyID, MyTitleID, MyActID)
            Call RefreshCustomerList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(0).Value

            Call DeleteCustomer(MyID)
            Call RefreshCustomerList()

        End If

    End Sub

    Private Sub ManageButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ManageButton.Click

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(0).Value
            Dim myAcID As Integer = 0

            If Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value.ToString() <> "" Then

                myAcID = Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value

            End If

            Call ManageCustomer(MyID, myAcID)
            Call RefreshCustomerList()

        End If

    End Sub

    Private Sub CustomerDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles CustomerDataGridView.CellContentClick

    End Sub

    Private Sub CustomerDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles CustomerDataGridView.CellDoubleClick

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyTitleID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dTitleID).Value
            Dim MyActID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value

            Call EditCustomer(MyID, MyTitleID, MyActID)
            Call RefreshCustomerList()

        End If

    End Sub

    Private Sub CustomerDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles CustomerDataGridView.DataError
        'MainMDI.MainStatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class