Public Class frmDeductionsList

    Private Sub frmDeductionsList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmDeductionsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmpDeductionsTableAdapter.Fill(Me.MyDataSet.EmpDeductions)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

        Dim cryRpt As New crDeductionsList
        cryRpt.SetDataSource(Me.MyDataSet)
        crViewer.ReportSource = cryRpt

    End Sub

End Class