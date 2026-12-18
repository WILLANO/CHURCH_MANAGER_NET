Public Class frmEmployeesList

    Private Sub frmEmployees_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'MyDataset.VacancyAppStatus' table. You can move, or remove it, as needed.
        Me.VacancyAppStatusTableAdapter.Fill(Me.MyDataset.VacancyAppStatus)

        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.DesignationsTableAdapter.Fill(Me.MyDataset.Designations)
        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)
        Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)



        Dim cryRpt As New crEmployeesList
        Dim myDataset As DataSet
        myDataset = Me.MyDataset
        cryRpt.SetDataSource(myDataset)

        crViewer.ReportSource = cryRpt


        '   crViewer.ReportSource = SourcePath & "\AppData\crEmployees.rpt"

    End Sub

    Private Sub CompanyInfoBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.CompanyInfoBindingSource.EndEdit()
        Me.CompanyInfoTableAdapter.Update(Me.MyDataset.CompanyInfo)

    End Sub

    Private Sub crViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles crViewer.Load

    End Sub
End Class