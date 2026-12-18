Public Class frmDepartmentList

    Private Sub frmDepartmentList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmDepartmentList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)

        Dim cryRpt As New crDepartmentList
        cryRpt.SetDataSource(Me.MyDataSet)
        crViewer.ReportSource = cryRpt


    End Sub

End Class