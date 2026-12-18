Public Class CommissionsStatusList

    Private Sub CommissionsStatusList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()

    End Sub

    Private Sub CommissionsStatusList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.CommissionsStatusTableAdapter.Fill(Me.MyDataset.CommissionsStatus)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddCommissionsStatusList()
        Call RefreshCommissionsStatusList()


    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.CommissionsStatusDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else
            Dim StatusID As Integer = Me.CommissionsStatusDataGridView.CurrentRow.Cells(0).Value
            Call EditCommissionsStatusList(StatusID)
            Call RefreshCommissionsStatusList()

        End If
    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click
        If Me.CommissionsStatusDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else
            Dim StatusID As Integer = Me.CommissionsStatusDataGridView.CurrentRow.Cells(0).Value
            Call CloneCommissionsStatusList(StatusID)
            Call RefreshCommissionsStatusList()

        End If
    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click
        If Me.CommissionsStatusDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else
            Dim StatusID As Integer = Me.CommissionsStatusDataGridView.CurrentRow.Cells(0).Value
            Call DeleteCommissionsStatusList(StatusID)
            Call RefreshCommissionsStatusList()

        End If
    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub


    Private Sub CommissionsStatusDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles CommissionsStatusDataGridView.DataError

        MainMDI.StatusLabel.Text = "Data is missing"

    End Sub
End Class