Public Class frmSalesStatusList

    Private Sub frmSalesStatusList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub frmSalesVisitList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.SalesStatusTableAdapter.Fill(Me.MyDataset.SalesStatus)
        Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)
        Me.SalesDetailsTableAdapter.Fill(Me.MyDataset.SalesDetails)
        Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)
        Me.ProductTableAdapter.Fill(Me.MyDataset.Product)
        Me.CustomerTableAdapter.Fill(Me.MyDataset.Customer)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crSalesStatusList 'As new Reportname
        'Declare a variable of the type Dataset
        Dim myDataset As DataSet
        'Assign the declared Dataset to Reportform Dataset        
        myDataset = Me.MyDataset
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(myDataset)
        'Set the CrystalReportViewer ReportSource as the report Document
        CrViewer.ReportSource = cryRpt


    End Sub
End Class