Public Class frmDepartmentsList

    Private Sub frmDepartments_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)

        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crDepartmentsList 'As new Reportname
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