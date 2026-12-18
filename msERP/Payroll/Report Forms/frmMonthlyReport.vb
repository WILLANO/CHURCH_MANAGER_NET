Public Class frmMonthlyReport

    Private Sub frmMonthlyReport_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmMonthlyReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

        Dim cryRpt As New crMonthlyStatutory
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("YearID", rptYearID)
        cryRpt.SetParameterValue("MonthID", rptMonthID)
        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

        crViewer.ReportSource = cryRpt

    End Sub


End Class