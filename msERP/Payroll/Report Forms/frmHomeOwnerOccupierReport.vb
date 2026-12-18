Public Class frmHomeOwnerOccupierReport

    Private Sub frmHomeOwnerOccupierReport_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmHomeOwnerOccupierReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmpOwnerOccupiedTableAdapter.Fill(Me.MyDataSet.EmpOwnerOccupied)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)

        Dim cryRpt As New crHomeOwnerOccupier
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("Year", rptYearID)
        cryRpt.SetParameterValue("Month", rptMonthID)
        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

        crViewer.ReportSource = cryRpt

    End Sub

End Class