Public Class frmVacancyList



    Private Sub frmVacancyList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)
        Me.VacancyTableAdapter.Fill(Me.MyDataset.Vacancy)
        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)
        Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)

        Dim cryRpt As New crVacancyList
        Dim myDataset As DataSet
        myDataset = Me.MyDataset
        cryRpt.SetDataSource(myDataset)

        crViewer.ReportSource = cryRpt

    End Sub

 End Class