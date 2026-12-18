Public Class frmBranchesList


    Private Sub frmBranchesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)
        Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)

        Dim cryRpt As New crBranchesList
        Dim myDataset As DataSet
        myDataset = Me.MyDataset
        cryRpt.SetDataSource(myDataset)

        crViewer.ReportSource = cryRpt



    End Sub
End Class