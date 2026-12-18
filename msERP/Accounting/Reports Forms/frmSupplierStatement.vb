Public Class frmSupplierStatement

    Dim frmCrStatus As Boolean = False

    Private Sub frmSupplierStatement_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmSupplierStatement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)

        'Declare the Report Document to bind the Embedded Report
        If rptInkind Then

            Dim cryRpt As New crInKindPaymentsStatement

            'Declare a variable of the type Dataset
            Dim myDataset As DataSet
            'Assign the declared Dataset to Reportform Dataset
            myDataset = Me.MyDataSet
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(myDataset)
            'Set the report parameters to the report Document
            Dim T As Date = MyStartDate.Date
            Dim S As Date = MyEndDate.Date

            '  cryRpt.SetParameterValue("Supplier", MySelectID)
            cryRpt.SetParameterValue("StartDate", T)
            cryRpt.SetParameterValue("EndDate", S)
            cryRpt.SetParameterValue("CompanyID", MyCompanyID)
            cryRpt.SetParameterValue("CheckApproval", CoApproveTransactions)

            'Set the parameter fields collection into the ReportViewer
            Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

            'Check whether there are Records
            If cryRpt.HasRecords = True Then
                crViewer.ReportSource = cryRpt
                Me.Show()
            Else
                MessageBox.Show("No Records available!")
                frmCrStatus = True
            End If

        Else
            Dim cryRpt As New crSupplierStatement

            'Declare a variable of the type Dataset
            Dim myDataset As DataSet
            'Assign the declared Dataset to Reportform Dataset
            myDataset = Me.MyDataSet
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(myDataset)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("Supplier", MySelectID)
            cryRpt.SetParameterValue("StartDate", MyStartDate)
            cryRpt.SetParameterValue("EndDate", MyEndDate)
            cryRpt.SetParameterValue("CompanyID", MyCompanyID)
            cryRpt.SetParameterValue("CheckApproval", CoApproveTransactions)

            'Set the parameter fields collection into the ReportViewer
            Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

            'Check whether there are Records
            If cryRpt.HasRecords = True Then
                crViewer.ReportSource = cryRpt
                Me.Show()
            Else
                MessageBox.Show("No Records available!")
                frmCrStatus = True
            End If

        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub frmSupplierStatement_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class