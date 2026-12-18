Public Class AssignmentTypesList

    Private Sub AssignmentTypesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.AssignmentTypesTableAdapter.Fill(Me.MyDataset.AssignmentTypes)

    End Sub

    Private Sub Closebtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
End Class