Public Class frmReconciliationStatement

    Dim frmCrStatus As Boolean = False

    Private Sub frmReconciliationStatement_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmReconciliationStatement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        Me.ReconciliationTypeTableAdapter.Fill(Me.MyDataSet.ReconciliationType)
        Me.ReconciliationDetailTableAdapter.Fill(Me.MyDataSet.ReconciliationDetail)
        Me.ReconciliationTableAdapter.Fill(Me.MyDataSet.Reconciliation)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crReconciliationStatement
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("ReconID", rptReconID)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document

        'Check whether there are Records
        If cryRpt.HasRecords = True Then
            crViewer.ReportSource = cryRpt
            Me.Show()
        Else
            MessageBox.Show("No records available to View!")
            frmCrStatus = True
        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub frmReconciliationStatement_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub
End Class