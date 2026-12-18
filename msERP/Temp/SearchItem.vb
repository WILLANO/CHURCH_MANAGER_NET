Public Class SearchItem

    Dim frmShown As Boolean = False

    Private Sub SearchItem_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub SearchItem_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        frmShown = True
    End Sub

    Private Sub SearchItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        frmShown = False
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)

    End Sub

    Private Sub ItemCodeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemCodeTextBox.TextChanged

        If Me.ItemCodeTextBox.Text <> "" Then
            Me.ItemsBindingSource.Filter = "ItemName Like '" & Me.ItemCodeTextBox.Text & "%'"
        Else
            Me.ItemsBindingSource.RemoveFilter()
        End If

    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click

        'My.Computer.Clipboard.SetText(Me.ItemCodeTextBox.Text)
        SrchItmCod = Me.ItemCodeTextBox.Text
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub ItemsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellContentClick

        If frmShown = True Then
            If Me.ItemsDataGridView.RowCount > 0 Then
                If Me.ItemsDataGridView.CurrentRow.Cells(Me.DgridItemCode.DisplayIndex).Value Is DBNull.Value Then _
                     Me.ItemsDataGridView.CurrentRow.Cells(Me.DgridItemCode.DisplayIndex).Value = ""
                Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(Me.DgridItemCode.DisplayIndex).Value
            End If
        End If

    End Sub

    Private Sub ItemsDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellDoubleClick

        If Me.ItemsDataGridView.RowCount > 0 Then
            If Me.ItemsDataGridView.CurrentRow.Cells(Me.DgridItemCode.DisplayIndex).Value Is DBNull.Value Then _
                 Me.ItemsDataGridView.CurrentRow.Cells(Me.DgridItemCode.DisplayIndex).Value = ""
            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(Me.DgridItemCode.DisplayIndex).Value
        Else
            Me.ItemCodeTextBox.Text = ""
        End If

        ' My.Computer.Clipboard.SetText(Me.ItemCodeTextBox.Text)
        SrchItmCod = Me.ItemCodeTextBox.Text
        Me.Close()

    End Sub

    Private Sub ItemsDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellEnter

        'If frmShown = True Then
        '    If Me.ItemsDataGridView.RowCount > 0 Then
        '        If Me.ItemsDataGridView.CurrentRow.Cells(Me.DgridItemCode.DisplayIndex).Value Is DBNull.Value Then _
        '             Me.ItemsDataGridView.CurrentRow.Cells(Me.DgridItemCode.DisplayIndex).Value = ""
        '        Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(Me.DgridItemCode.DisplayIndex).Value
        '    End If
        'End If

    End Sub
End Class