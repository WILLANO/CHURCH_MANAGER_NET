Public Class frmCustomerRefund

    Private Sub frmCustomerRefund_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmCustomerRefund_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.PaymentDetailsTableAdapter.Fill(Me.MyDataSet.PaymentDetails)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crCustomerRefund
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

    Private Sub crViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles crViewer.Load

    End Sub

End Class