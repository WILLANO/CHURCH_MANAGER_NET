Public Class myTest

    Private Sub myTest_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ActivityContributionsQueryTableAdapter.Fill(Me.myDataSet.ActivityContributionsQuery)

    End Sub
End Class