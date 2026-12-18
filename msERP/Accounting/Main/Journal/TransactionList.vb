Public Class TransactionList

    Private Sub TransactionList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub TransactionList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)

    End Sub

End Class