Public Class ConversionStatusList

    Private Sub ConversionStatusList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ConversionStatusList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ConversionStatusTableAdapter.Fill(Me.MyDataSet.ConversionStatus)

    End Sub

    Private Sub ConversionStatusList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Me.ConversionStatusDataGridView.Focus()
    End Sub


    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddConversionStatus()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.ConversionStatusDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call EditConversionStatus(Me.ConversionStatusDataGridView.CurrentRow.Cells(Me.dgridConversionStatusID.DisplayIndex).Value)
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.ConversionStatusDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call DeleteConversionStatus(Me.ConversionStatusDataGridView.CurrentRow.Cells(Me.dgridConversionStatusID.DisplayIndex).Value)
        End If

    End Sub

End Class