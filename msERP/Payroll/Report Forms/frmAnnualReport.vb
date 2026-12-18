Public Class frmAnnualReport

    Private Sub frmAnnualReport_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmAnnualReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

        Dim cryRpt As New crAnnualStatutory
        cryRpt.SetDataSource(Me.MyDataSet)
        cryRpt.SetParameterValue("YearID", rptYearID)

        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

        crViewer.ReportSource = cryRpt

    End Sub

    Private Sub CompanyInfoBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.CompanyInfoBindingSource.EndEdit()
        Me.CompanyInfoTableAdapter.Update(Me.MyDataSet.CompanyInfo)

    End Sub

    Private Sub crViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles crViewer.Load

    End Sub

End Class