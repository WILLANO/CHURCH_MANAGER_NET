Public Class frmCustomerStatement

    Dim frmCrStatus As Boolean = False

    Private Sub frmCustomerStatement_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmCustomerStatement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)

        If rptInKindSelectID = 5 Then
            Me.Text = "Members Statement"
            'Declare the Report Document to bind the Embedded Report
            Dim cryRpt As New crCustomerStatement
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("CustomerID", MySelectID)
            cryRpt.SetParameterValue("StartDate", MyStartDate)
            cryRpt.SetParameterValue("EndDate", MyEndDate)
            cryRpt.SetParameterValue("CheckApproval", CoApproveTransactions)

            'Set the parameter fields collection into the ReportViewer
            Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
            'Set the CrystalReportViewer ReportSource as the report Document

            If cryRpt.HasRecords = True Then
                crViewer.ReportSource = cryRpt
                Me.Show()
            Else
                MessageBox.Show("No records available to View!")
                frmCrStatus = True
            End If

        ElseIf rptInKindSelectID = 6 Then
            Me.Text = "Payments Received In-Kind"
            'Declare the Report Document to bind the Embedded Report
            Dim cryRpt As New crInKindReceivedStatement
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("StartDate", MyStartDate)
            cryRpt.SetParameterValue("EndDate", MyEndDate)
            cryRpt.SetParameterValue("CheckApproval", CoApproveTransactions)

            'Set the parameter fields collection into the ReportViewer
            Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
            'Set the CrystalReportViewer ReportSource as the report Document

            If cryRpt.HasRecords = True Then
                crViewer.ReportSource = cryRpt
                Me.Show()
            Else
                MessageBox.Show("No records available to View!")
                frmCrStatus = True
            End If

        ElseIf rptInKindSelectID = 7 Then
            Me.Text = "Payments Made In- Kind"
            'Declare the Report Document to bind the Embedded Report
            Dim cryRpt As New crInKindPaymentsStatement
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("StartDate", rptStartDate)
            cryRpt.SetParameterValue("EndDate", rptEndDate)
            ' cryRpt.SetParameterValue("CompanyID", MyCompanyID)
            cryRpt.SetParameterValue("CheckApproval", True)

            'Set the parameter fields collection into the ReportViewer
            Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
            'Set the CrystalReportViewer ReportSource as the report Document

            If cryRpt.HasRecords = True Then
                crViewer.ReportSource = cryRpt
                Me.Show()
            Else
                MessageBox.Show("No records available to View!")
                frmCrStatus = True
            End If

        Else
            Me.Text = "Members Overall Statement"
            'Declare the Report Document to bind the Embedded Report
            Dim cryRpt As New crCustomerStatement
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("CustomerID", MySelectID)
            cryRpt.SetParameterValue("StartDate", MyStartDate)
            cryRpt.SetParameterValue("EndDate", MyEndDate)
            cryRpt.SetParameterValue("CheckApproval", CoApproveTransactions)

            'Set the parameter fields collection into the ReportViewer
            Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
            'Set the CrystalReportViewer ReportSource as the report Document

            If cryRpt.HasRecords = True Then
                crViewer.ReportSource = cryRpt
                Me.Show()
            Else
                MessageBox.Show("No records available to View!")
                frmCrStatus = True
            End If

        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub frmCustomerStatement_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class