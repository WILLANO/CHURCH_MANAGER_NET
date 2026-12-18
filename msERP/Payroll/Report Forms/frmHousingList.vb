Public Class frmHousingList

    Private Sub frmHousingList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmHousingList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)

        Dim cryRpt As New crHousingList
        cryRpt.SetDataSource(Me.MyDataSet)
        crViewer.ReportSource = cryRpt

    End Sub

End Class