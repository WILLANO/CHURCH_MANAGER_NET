
Public Class ClassOfTransList

    Private Sub ClassOfTransList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ClassOfTransList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ClassOfTransBindingSource.Filter = "CompanyID =" & MyCompanyID
        Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddClass()
        Call RefreshClassList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.ClassOfTransDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ClassOfTransDataGridView.CurrentRow.Cells(0).Value

            Call EditClass(MyID)
            Call RefreshClassList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.ClassOfTransDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ClassOfTransDataGridView.CurrentRow.Cells(0).Value

            Call CloneClass(MyID)
            Call RefreshClassList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.ClassOfTransDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ClassOfTransDataGridView.CurrentRow.Cells(0).Value

            Call DeleteClass(MyID)
            Call RefreshClassList()

        End If

    End Sub

    Private Sub ClassOfTransDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ClassOfTransDataGridView.CellContentClick

    End Sub

    Private Sub ClassOfTransDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ClassOfTransDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class