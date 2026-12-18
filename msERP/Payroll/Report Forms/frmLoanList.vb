Public Class frmLoanList

    Private Sub frmLoanList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmLoanList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)

        Dim cryRpt As New crLoanList
        cryRpt.SetDataSource(Me.MyDataSet)
        crViewer.ReportSource = cryRpt

    End Sub

End Class