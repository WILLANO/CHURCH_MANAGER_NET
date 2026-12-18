Public Class frmProductList

    Private Sub frmProductList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
    End Sub

    Private Sub frmProductList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)
        Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)
        Me.SalesDetailsTableAdapter.Fill(Me.MyDataset.SalesDetails)
        Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)
        Me.ProductTableAdapter.Fill(Me.MyDataset.Product)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crProductList 'As new Reportname
        'Declare a variable of the type Dataset
        Dim myDataset As DataSet
        'Assign the declared Dataset to Reportform Dataset
        myDataset = Me.MyDataset
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(myDataset)
        'Set the CrystalReportViewer ReportSource as the report Document
        crViewer.ReportSource = cryRpt

    End Sub


End Class