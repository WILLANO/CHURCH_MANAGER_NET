Public Class frmSlipReport

    Private Sub frmSlipReport_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmSlipReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

        'Instantiate the Report
        Dim cryRpt As New crPayslip
        'Set the Report Document Datasource 
        cryRpt.SetDataSource(Me.MyDataSet)

        cryRpt.SetParameterValue("EmpID", rptEmpID)
        cryRpt.SetParameterValue("YearID", rptYearID)
        cryRpt.SetParameterValue("MonthID", rptMonthID)

        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

        Me.crViewer.ReportSource = cryRpt

    End Sub

End Class