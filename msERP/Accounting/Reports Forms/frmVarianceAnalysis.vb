Public Class frmVarianceAnalysis

    Private Sub frmVarianceAnalysis_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmVarianceAnalysis_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.BudgetTableAdapter.Fill(Me.MyDataSet.Budget)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.AcHeadingTableAdapter.Fill(Me.MyDataSet.AcHeading)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.AcBSTypeTableAdapter.Fill(Me.MyDataSet.AcBSType)


        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crMy_VarianceAnalysis
        'Declare a variable of the type Dataset
        Dim myDataset As DataSet
        'Assign the declared Dataset to Reportform Dataset
        myDataset = Me.MyDataSet
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(myDataset)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("EndDate", Date.Today())

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

        'Set the CrystalReportViewer ReportSource as the report Document
        crViewer.ReportSource = cryRpt

    End Sub

End Class