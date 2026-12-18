Public Class ChargePerList

    Private Sub ChargePerList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ChargePerList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub ChargePerList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ChargePerTableAdapter.Fill(Me.MyDataSet.ChargePer)

    End Sub

    Private Sub ChargePerList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Me.ChargePerDataGridView.Focus()
    End Sub


    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddChargePer()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.ChargePerDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call EditChargePer(Me.ChargePerDataGridView.CurrentRow.Cells(Me.dgridChargePerID.DisplayIndex).Value)
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.ChargePerDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call DeleteChargePer(Me.ChargePerDataGridView.CurrentRow.Cells(Me.dgridChargePerID.DisplayIndex).Value)
        End If

    End Sub

End Class