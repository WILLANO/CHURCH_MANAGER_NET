Public Class MinistryList

    Private Sub MinistryList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub MinistryList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub MinistryList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

    End Sub

    Private Sub MinistryList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.MinistryTableAdapter.Fill(Me.MyDataSet.Ministry)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddMinistry()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.MinistryDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call EditMinistry(Me.MinistryDataGridView.CurrentRow.Cells(Me.dgridMinistryID.DisplayIndex).Value)
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.MinistryDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call DeleteMinistry(Me.MinistryDataGridView.CurrentRow.Cells(Me.dgridMinistryID.DisplayIndex).Value)
        End If

    End Sub
End Class