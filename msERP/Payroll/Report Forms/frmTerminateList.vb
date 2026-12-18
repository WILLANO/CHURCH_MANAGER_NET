Public Class frmTerminateList

    Private Sub frmTerminateList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmTerminateList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmpTerminateTableAdapter.Fill(Me.MyDataSet.EmpTerminate)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        Dim cryRpt As New crTerminateList
        cryRpt.SetDataSource(Me.MyDataSet)
        crViewer.ReportSource = cryRpt

    End Sub

End Class