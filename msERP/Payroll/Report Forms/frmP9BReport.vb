Public Class frmP9BReport

    Private Sub frmP9BReport_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmP9BReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)

        Dim cryRpt As New crP9B
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("YearID", rptYearID)
        cryRpt.SetParameterValue("EmployeeID", rptEmpID)
        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

        crViewer.ReportSource = cryRpt

    End Sub

End Class