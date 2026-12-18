Public Class PayGradesList

    Private Sub PayGradesList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub PayGradesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.PayGradesTableAdapter.Fill(Me.MyDataset.PayGrades)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddPayGradesList()
        Call RefreshPayGradesList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.PayGradesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim PayGradeID As Integer = Me.PayGradesDataGridView.CurrentRow.Cells(0).Value
            Call EditPayGradesList(PayGradeID)
            Call RefreshPayGradesList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.PayGradesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim PayGradeID As Integer = Me.PayGradesDataGridView.CurrentRow.Cells(0).Value
            Call ClonePayGradesList(PayGradeID)
            Call RefreshPayGradesList()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.PayGradesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim PayGradeID As Integer = Me.PayGradesDataGridView.CurrentRow.Cells(0).Value
            Call DeletePayGradesList(PayGradeID)
            Call RefreshPayGradesList()

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub
End Class