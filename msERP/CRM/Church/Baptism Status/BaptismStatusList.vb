Public Class BaptismStatusList

    Private Sub BaptismStatusList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub BaptismStatusList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.BaptismStatusTableAdapter.Fill(Me.MyDataSet.BaptismStatus)

    End Sub

    Private Sub BaptismStatusList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Me.BaptismStatusDataGridView.Focus()
    End Sub


    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddBaptismStatus()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.BaptismStatusDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call EditBaptismStatus(Me.BaptismStatusDataGridView.CurrentRow.Cells(Me.dgridBaptismStatusID.DisplayIndex).Value)
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.BaptismStatusDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call DeleteBaptismStatus(Me.BaptismStatusDataGridView.CurrentRow.Cells(Me.dgridBaptismStatusID.DisplayIndex).Value)
        End If

    End Sub

End Class