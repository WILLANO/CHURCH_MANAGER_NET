Public Class frmProductCommissionList

    Private Sub frmProductCommissionList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
    End Sub

    Private Sub frmProductCommissionList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.SalesDetailsTableAdapter.Fill(Me.MyDataset.SalesDetails)
        Me.ProductTableAdapter.Fill(Me.MyDataset.Product)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crProductCommissionList 'As new Reportname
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