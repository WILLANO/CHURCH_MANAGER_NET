Public Class frmSupplierRefund

    Private Sub frmSupplierRefund_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmSupplierRefund_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'MyDataSet.Employee' table. You can move, or remove it, as needed.
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.PaymentDetailsTableAdapter.Fill(Me.MyDataSet.PaymentDetails)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crSupplierRefund
        'Declare a variable of the type Dataset
        Dim myDataset As DataSet
        'Assign the declared Dataset to Reportform Dataset
        myDataset = Me.MyDataSet
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(myDataset)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("JournalID", rptMyID)
        cryRpt.SetParameterValue("CompanyID", MyCompanyID)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document
        crViewer.ReportSource = cryRpt

    End Sub

End Class