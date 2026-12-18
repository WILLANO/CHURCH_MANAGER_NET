Public Class Currency

    Private _currencyID As Integer = 0
    Dim frmAnother As Boolean = False


    Private Sub Currency_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)

    End Sub
End Class