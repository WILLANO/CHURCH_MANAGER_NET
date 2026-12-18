Public Class ActivityList

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False

    Private Sub ActivityList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub ActivityList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        FrmClosing = True
    End Sub

    Private Sub ActivityList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ActivityBindingSource.Filter = "Reserved = False"
        Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)

    End Sub

    Private Sub ActivityList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
    End Sub

    Private Sub ActivityDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ActivityDataGridView.CellContentClick

    End Sub
    Private Sub ActivityDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ActivityDataGridView.CellDoubleClick

    End Sub
    Private Sub ActivityDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ActivityDataGridView.DataError

    End Sub


    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddActivity()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.ActivityDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ActivityDataGridView.CurrentRow.Cells(Me.dgridActivityID.DisplayIndex).Value

            Call EditActivity(MyID)

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.ActivityDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ActivityDataGridView.CurrentRow.Cells(Me.dgridActivityID.DisplayIndex).Value

            Call CloneActivity(MyID)

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.ActivityDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ActivityDataGridView.CurrentRow.Cells(Me.dgridActivityID.DisplayIndex).Value

            Call DeleteActivity(MyID)

        End If

    End Sub

End Class