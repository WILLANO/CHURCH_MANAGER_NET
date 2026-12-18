Public Class PastoralList

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False


    Private Sub PastoralList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub PastoralList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        FrmClosing = True
    End Sub

    Private Sub PastoralList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.PastoralTableAdapter.Fill(Me.MyDataSet.Pastoral)

    End Sub

    Private Sub PastoralList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
    End Sub


    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddPastoral()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.PastoralDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PastoralDataGridView.CurrentRow.Cells(Me.dgridPastoralID.DisplayIndex).Value

            Call EditPastoral(MyID)

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.PastoralDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PastoralDataGridView.CurrentRow.Cells(Me.dgridPastoralID.DisplayIndex).Value

            Call ClonePastoral(MyID)

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.PastoralDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PastoralDataGridView.CurrentRow.Cells(Me.dgridPastoralID.DisplayIndex).Value

            Call DeletePastoral(MyID)

        End If

    End Sub

End Class