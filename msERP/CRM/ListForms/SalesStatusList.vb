Public Class SalesStatusList

    Private Sub SalesStatusList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub SalesStatusList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.SalesStatusTableAdapter.Fill(Me.MyDataset.SalesStatus)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddSalesStatusList()
        Call RefreshSalesStatusList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.SalesStatusDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim SalesStatusID As Integer = Me.SalesStatusDataGridView.CurrentRow.Cells(0).Value

            Call EditSalesStatusList(SalesStatusID)
            Call RefreshSalesStatusList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.SalesStatusDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim SalesStatusID As Integer = Me.SalesStatusDataGridView.CurrentRow.Cells(0).Value

            Call CloneSalesStatusList(SalesStatusID)
            Call RefreshSalesStatusList()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.SalesStatusDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim SalesStatusID As Integer = Me.SalesStatusDataGridView.CurrentRow.Cells(0).Value

            Call DeleteSalesStatusList(SalesStatusID)
            Call RefreshSalesStatusList()

        End If


    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()

    End Sub


    Private Sub SalesStatusDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles SalesStatusDataGridView.DataError

        MainMDI.StatusLabel.Text = "Data Missing"

    End Sub

End Class