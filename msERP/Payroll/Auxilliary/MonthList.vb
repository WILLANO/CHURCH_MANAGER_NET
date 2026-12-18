Public Class MonthList


    Private Sub PayrollMonthBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.PayrollMonthBindingSource.EndEdit()
        Me.PayrollMonthTableAdapter.Update(Me.MyDataSet.PayrollMonth)

    End Sub

    Private Sub PayrollMonthList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'MyDataSet.PayrollYear' table. You can move, or remove it, as needed.
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)

        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)

    End Sub
End Class