Public Class frmFeesList

    Private Sub frmFeesList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmFeesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crFeesList 'As new Reportname
        'Declare a variable of the type Dataset
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        'cryRpt.SetParameterValue("StartDate", rptStartDate)
        'cryRpt.SetParameterValue("EndDate", rptEndDate)
        'Set the parameter fields collection into the ReportViewer
        'Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document
        crViewer.ReportSource = cryRpt

    End Sub

End Class