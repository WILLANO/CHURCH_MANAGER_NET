Public Class frmEmpLeaveAppList

    Private Sub LeaveAppBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.LeaveAppBindingSource.EndEdit()
        Me.LeaveAppTableAdapter.Update(Me.MyDataset.LeaveApp)

    End Sub

    Private Sub frmEmpLeaveAppList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.LeaveTypesTableAdapter.Fill(Me.MyDataset.LeaveTypes)
        Me.LeaveAppStatusTableAdapter.Fill(Me.MyDataset.LeaveAppStatus)
        Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)

        Dim cryRpt As New crEmpLeaveAppList
        Dim myDataset As DataSet
        myDataset = Me.MyDataset
        cryRpt.SetDataSource(myDataset)

        crViewer.ReportSource = cryRpt


    End Sub
End Class