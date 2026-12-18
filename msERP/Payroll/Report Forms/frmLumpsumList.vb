Public Class frmLumpsumList

    Private Sub frmLumpsumList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmLumpsumList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmpLumpsumTableAdapter.Fill(Me.MyDataSet.EmpLumpsum)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

        Dim cryRpt As New crLumpsumList
        cryRpt.SetDataSource(Me.MyDataSet)
        crViewer.ReportSource = cryRpt

    End Sub

End Class