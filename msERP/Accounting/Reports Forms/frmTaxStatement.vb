Public Class frmTaxStatement

    Dim frmCrStatus As Boolean = False

    Private Sub frmTaxStatement_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmTaxStatement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crTaxStatement
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("StartDate", rptStartDate)
        cryRpt.SetParameterValue("EndDate", rptEndDate)
        cryRpt.SetParameterValue("CompanyID", MyCompanyID)

        'Set the parameter fields collection into the ReportViewer
        Me.CrViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document

        If cryRpt.HasRecords = True Then
            CrViewer.ReportSource = cryRpt
            Me.Show()
        Else
            MessageBox.Show("No records available to View!")
            frmCrStatus = True
        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub frmTaxStatement_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class