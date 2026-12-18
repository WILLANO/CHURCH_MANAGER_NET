Public Class frmFurnitureList

    Private Sub frmFurnitureList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmFurnitureList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)

        Dim cryRpt As New crFurniture
        cryRpt.SetDataSource(Me.MyDataSet)
        crViewer.ReportSource = cryRpt

    End Sub

End Class