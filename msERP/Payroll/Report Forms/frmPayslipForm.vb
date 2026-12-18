Public Class frmPayslipForm

    Private Sub frmPayslipForm_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmPayslipForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)

        Dim cryRpt As New crPayslip
        cryRpt.SetDataSource(Me.MyDataSet)
        crViewer.ReportSource = cryRpt

    End Sub

End Class