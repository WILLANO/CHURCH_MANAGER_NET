Public Class frmEmpAssignmentsList

    Private Sub AssignmentsControlBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.AssignmentsControlBindingSource.EndEdit()
        Me.AssignmentsControlTableAdapter.Update(Me.MyDataset.AssignmentsControl)

    End Sub

    Private Sub frmEmpAssignmentsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)
        Me.AssignmentsTableAdapter.Fill(Me.MyDataset.Assignments)
        Me.AssignmentTypesTableAdapter.Fill(Me.MyDataset.AssignmentTypes)
        Me.AssignmentsControlTableAdapter.Fill(Me.MyDataset.AssignmentsControl)


        Dim cryRpt As New crEmpAssignmentsList
        Dim myDataset As DataSet
        myDataset = Me.MyDataset
        cryRpt.SetDataSource(myDataset)

        crViewer.ReportSource = cryRpt

    End Sub

    Private Sub CrViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CrViewer.Load

    End Sub
End Class