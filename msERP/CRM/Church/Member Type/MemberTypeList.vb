Public Class MemberTypeList

    Private Sub MemberTypeList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub MemberTypeList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.MemberTypeTableAdapter.Fill(Me.MyDataSet.MemberType)

    End Sub

    Private Sub MemberTypeList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Me.MemberTypeDataGridView.Focus()
    End Sub


    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddMemberType()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.MemberTypeDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call EditMemberType(Me.MemberTypeDataGridView.CurrentRow.Cells(Me.dgridMemberTypeID.DisplayIndex).Value)
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.MemberTypeDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else
            Call DeleteMemberType(Me.MemberTypeDataGridView.CurrentRow.Cells(Me.dgridMemberTypeID.DisplayIndex).Value)
        End If

    End Sub

End Class